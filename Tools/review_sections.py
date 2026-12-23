"""Audit the last complete Quest pair offline. All distances are model mm."""
import argparse
import csv
from datetime import datetime, timedelta, timezone
import json
from pathlib import Path
import re
from statistics import median
from itertools import groupby

NAME = re.compile(r'section_(desk_(\d{8}_\d{6}_\d{3})_[0-9a-f]{6})_(\d{9})\.csv$')
ACTIVE = {'TASK_Slide','TASK_Fine','TASK_Turn','TASK_Pick','TASK_First','TASK_Second'}
TZ = timezone(timedelta(hours=8))

def read(path):
    with path.open(encoding='utf-8-sig',newline='') as f:
        return [r for r in csv.DictReader(f) if None not in r and None not in r.values() and r.get('elapsed_s')]

def time(r):
    return float(r['elapsed_s'])

def stamp(r):
    return datetime.fromisoformat(r['utc'].replace('Z','+00:00')).astimezone(TZ).isoformat(timespec='milliseconds')

def pair(rows):
    # A new trial file is opened on each entry. Never join across files.
    done = []
    for i,r in enumerate(rows):
        if r['event']!='submit' or not all(r.get(k) for k in ('mark_ok','answer_ok','answer_yes','marked_z_mm','mark_error_mm','cut_mm')):
            continue
        run=[x for x in rows[:i+1] if x['run']==r['run'] and x['question']==r['question']]
        events=[x['event'] for x in run]
        if not all(k in events for k in ('begin','lock_plane','mark')): continue
        if not events.index('begin')<events.index('lock_plane')<events.index('mark')<len(run)-1: continue
        done.append(run[events.index('begin'):])
    for first,second in reversed(list(zip(done,done[1:]))):
        if (first[0]['question'],second[0]['question'])==('1','2') and time(first[-1])<=time(second[0]):
            return first,second

def order(match):
    base=datetime.strptime(match[2],'%Y%m%d_%H%M%S_%f')
    t=datetime.strptime(match[3],'%H%M%S%f').time()
    opened=datetime.combine(base.date(),t)
    return opened+timedelta(days=opened<base)

def latest(root,handoff=False):
    files=[(order(m),p,m[1]) for p in (root/'Trials').glob('*.csv') if (m:=NAME.search(p.name))]
    for opened,path,stem in sorted(files,reverse=True):
        rows=read(path)
        runs=rows if handoff else pair(rows)
        if not runs: continue
        tracks=list((root/'Tracking').glob('*'+stem+'.csv'))
        if not tracks: raise ValueError('Missing paired tracking file '+stem+'.csv')
        tracking=read(max(tracks,key=lambda p:p.stat().st_size))
        return path,runs,tracking
    raise ValueError('No full two-submission Quest session found')

def handoff_audit(rows,tracking):
    # Inspect the latest file even if the participant stopped after practice.
    configs=[r for r in rows if r['event']=='configure']
    sole=[r for r in configs if r['card_available']=='False' and r['phone_available']=='True']
    blocked=[r for r in rows if r['event']=='none' and r['card_available']==r['phone_available']=='False']
    sections=[]
    pending=None
    for i,r in enumerate(rows):
        if r['event']=='reject':
            pending=r
        if r['event'] not in ('begin','resume_slice'): continue
        prev=pending
        pending=None
        if r['source']!='phone': continue
        stop=next((j for j in range(i+1,len(rows)) if rows[j]['event'] in
                   ('reject','practice','lock_plane','exit','begin','resume_slice')),len(rows)-1)
        end=rows[stop]
        frames=[f for f in tracking if f['guide']=='task_'+r['question'] and
                time(r)<=time(f)<=time(end) and f['phase'] in ('TASK_Slide','TASK_Fine')
                and f['event']=='frame']
        valid=[f for f in frames if f['valid']=='True' and f['cut_mm']]
        jump=round(float(valid[0]['cut_mm'])-float(prev['cut_mm']),2) if prev and valid else None
        sections.append(dict(question=r['question'],event=r['event'],
            selection=r.get('selection') or ('phone_only' if r['card_available']=='False' else 'both_phone'),
            previous=prev['source'] if prev else None,same_run=prev['run']==r['run'] if prev else None,
            jump_mm=jump,valid=len(valid),frames=len(frames),modes=sorted({f['mode'] for f in frames}),
            gain=motion_audit(rows[i:stop+1],frames)['slide_gain'],
            losses=sum(e['event']=='lost' for e in rows[i:stop+1]),end=end['event'],cut_mm=float(end['cut_mm'])))
    return dict(phone_only_configurations=len(sole),selected_phone=sum(r['source']=='phone' for r in sole),
                no_tool_confirmations_blocked=len(blocked),phone_segments=sections)

def motion_audit(run,frames):
    # Require observed travel, rather than inferring a gain from the menu.
    result={}
    for stage in ('Slide','Fine'):
        ratios=[]
        anchor=None
        for f in frames:
            if (f['phase']!='TASK_'+stage or f['valid']!='True' or
                    not f['x_mm'] or not f['cut_mm'] or not 0<float(f['cut_mm'])<600):
                anchor=None
                continue
            x,y=float(f['x_mm']),float(f['cut_mm'])
            if anchor is None or time(f)-last>.25 or f['mode']!=mode:
                anchor=x,y
            last,mode=time(f),f['mode']
            if abs(x-anchor[0])>=1:
                ratios.append((y-anchor[1])/(x-anchor[0]))
        result[stage.lower()+'_gain']=round(median(ratios),3) if ratios else None
    switch=next((e for e in run if e['event']=='fine'),None)
    fine=[f for f in frames if f['phase']=='TASK_Fine' and f['valid']=='True' and f['cut_mm'] and f['x_mm']]
    first=fine[0] if fine else None
    lock=next((e for e in run if e['event'] in ('lock_plane','practice')),None)
    xs=[float(f['x_mm']) for f in fine]
    result['fine_duration_s']=round(time(lock)-time(switch),3) if switch and lock else None
    result['fine_valid_samples']=len(xs)
    result['fine_x_span_mm']=round(max(xs)-min(xs),2) if xs else None
    result['fine_correction_mm']=(round(float(lock['cut_mm'])-float(switch['cut_mm']),2)
                                  if switch and lock else None)
    result['fine_motion']=('not_entered' if not switch else 'no_valid_sample' if not first
                           else 'stationary' if max(xs)==min(xs)
                           else 'insufficient_motion' if result['fine_gain'] is None
                           else 'measured')
    result['fine_entry_jump_mm']=(round(float(first['cut_mm'])-float(switch['cut_mm']),2)
                                  if switch and first else None)
    result['render_scales']=sorted({float(f['render_scale']) for f in frames if f.get('render_scale')})
    result['rule_version']=run[0].get('rule_version') or 'legacy'
    result['direct_short_ok']=bool(run[0]['travel_cm']=='10' and not switch
        and run[0].get('split')=='False' and result['slide_gain'] is not None
        and abs(result['slide_gain']-6)<.05
        and all(r['travel_cm']=='10' for r in run if r['event']=='resume_slice'))
    result['legacy_short_ok']=bool(run[0]['travel_cm']=='10' and run[0]['assumed_mm']=='4'
        and run[0]['split']=='True' and switch and first
        and result['slide_gain'] is not None and abs(result['slide_gain']-6)<.05
        and result['fine_gain'] is not None and abs(result['fine_gain']-2)<.05)
    result['short_protocol_ok']=result['direct_short_ok'] if result['rule_version']=='desk-direct-v1' else result['legacy_short_ok']
    return result

def summary(run,tracking):
    start,end=run[0],run[-1]
    q=int(end['question'])
    tag='task_'+str(q)
    events=[r for r in tracking if r['guide']==tag and time(start)-.020<=time(r)<=time(end)+.002]
    b=[i for i,r in enumerate(events) if r['event']=='task_begin']
    e=[i for i,r in enumerate(events) if r['event']=='task_submit']
    if not b or not e or b[-1]>=e[-1]: raise ValueError('Missing tracking boundaries for Q'+str(q))
    events=events[b[-1]:e[-1]+1]
    frames=[r for r in events if r['phase'] in ACTIVE and r['event'] in ('frame','press','release')]
    hz=[float(r['app_fps']) for r in frames if float(r['app_fps'])>0]
    if not hz: raise ValueError('No application FPS for Q'+str(q))
    lock=next(r for r in run if r['event']=='lock_plane')
    mark=next(r for r in reversed(run) if r['event']=='mark')
    z=float(end['marked_z_mm'])
    a,b=float(end['A_gap_mm']),float(end['B_gap_mm'])
    goal=-100 if a>b else 150
    delta=z-goal
    cut=float(lock['cut_mm'])-float(end['target_mm'])
    if (abs(cut-float(end['cut_error_mm']))>.02 or abs(abs(delta)-float(end['mark_error_mm']))>.02
        or (abs(delta)<=25)!=(end['mark_ok']=='True')
        or ((a>62)==(end['answer_yes']=='True'))!=(end['answer_ok']=='True')):
        raise ValueError('Score mismatch: Q'+str(q))
    gaps=[]
    for r in run:
        if r['event']=='lost': gaps.append([r['stage'],time(r),None])
        if r['event']=='track' and gaps and gaps[-1][2] is None: gaps[-1][2]=round(time(r)-gaps[-1][1],3)
    parts=[]
    # Keep decision-only intervals out of both tracking rate and missing time.
    for (phase,mode),seq in groupby(events,lambda r:(r['phase'],r['mode'])):
        if phase not in ACTIVE: continue
        group=list(seq)
        chunk=[r for r in group if r['event'] in ('frame','press','release')]
        if not chunk: continue
        first=next((r for r in chunk if r['valid']=='True'),None)
        valid=sum(r['valid']=='True' for r in chunk)
        dt=time(chunk[-1])-time(chunk[0])
        parts.append(dict(stage=phase,tool=mode,valid=valid,n=len(chunk),
                          acquire_s=round(time(first)-time(group[0]),3) if first else None,
                          hz=round((len(chunk)-1)/dt,2) if dt>0 else None,
                          fps_median=median(float(r['app_fps']) for r in chunk),
                          invalid=[(k,len(list(g))) for k,g in groupby((r['match'] for r in chunk if r['valid']!='True'))][:12]))
    return dict(q=q,begin=stamp(events[0]),submit=stamp(events[-1]),travel_cm=start['travel_cm'],
                **motion_audit(run,frames),
                fine=any(r['event']=='fine' for r in run),cut_mm=float(lock['cut_mm']),cut_delta=round(cut,2),
                mark_z=z,mark_delta=round(delta,2),mark_ok=end['mark_ok'],answer=end['answer_yes'],answer_ok=end['answer_ok'],
                gap_A=a,gap_B=b,seconds=float(end['duration_s']),slide_s=round(time(lock)-time(start),3),
                pick_s=round(time(mark)-time(lock),3),losses=int(end['losses']),lost_s=float(end['lost_s']),
                gaps=gaps,pauses=sum(r['event']=='pause' for r in run),
                valid=sum(f['valid']=='True' for f in frames),samples=len(frames),
                fps_median=median(hz),fps_min=min(hz),fps_max=max(hz),parts=parts,
                update_fps=end.get('update_fps'),max_interval_ms=end.get('max_interval_ms'),
                over_33ms=end.get('over_33ms'),mark_tool=end.get('mark_source') or
                ('pen' if mark['marked_y_mm'] else mark['source']))

if __name__=='__main__':
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--logs',type=Path,default=Path(__file__).resolve().parents[1]/'Logs')
    parser.add_argument('--handoff',action='store_true',help='Audit the newest file including practice-only runs.')
    parser.add_argument('--require-short',action='store_true',
                        help='Check both 10 cm trials against their logged protocol (direct 6x or legacy two-stage).')
    args=parser.parse_args()
    if args.handoff and args.require_short: parser.error('Choose one audit mode.')
    path,runs,tracking=latest(args.logs,args.handoff)
    print(path)
    if args.handoff:
        print(json.dumps(handoff_audit(runs,tracking),indent=2))
        raise SystemExit
    results=[summary(run,tracking) for run in runs]
    print(json.dumps(results,indent=2))
    if args.require_short and not all(r['short_protocol_ok'] for r in results):
        missing=', '.join(f"Q{r['q']} ({r['travel_cm']} cm, fine: {r['fine_motion']})"
                          for r in results if not r['short_protocol_ok'])
        parser.error('Short-travel protocol unverified for '+missing)
