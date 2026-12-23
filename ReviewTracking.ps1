# Run without arguments to copy the latest session from the USB headset.
# -File reads a previously archived CSV, even when no headset is connected.
[CmdletBinding()]
param(
    [string] $File,
    [switch] $Guided,
    [string] $Adb = "$env:ProgramFiles\Unity\Hub\Editor\6000.7.1f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe"
)
$ErrorActionPreference = 'Stop'
if (-not $File) {
    $remote = '/sdcard/Android/data/com.slicelab.quest.phone/files/Tracking'
    $names = @(& $Adb -d shell ls -1 $remote | Where-Object { $_ -match '^desk_\d{8}_\d{6}_\d{3}_[0-9a-f]{6}\.csv$' } | Sort-Object -Descending)
    if ($LASTEXITCODE -ne 0 -or !$names.Count) { throw 'No readable tracking sessions on USB device.' }
    $archive = Join-Path $PSScriptRoot 'Logs\Tracking'
    [void][IO.Directory]::CreateDirectory($archive)
    $File = Join-Path $archive ((Get-Date -Format 'yyyyMMdd_HHmmss_fff') + '_' + $names[0])
    & $Adb -d pull "$remote/$($names[0])" $File
    if ($LASTEXITCODE -ne 0) { throw 'CSV pull failed.' }
    Write-Host "Snapshot $File"
}
# Ignore a partial final line if the app is still appending to a session.
$records = @(Import-Csv -LiteralPath $File | Where-Object { $_.proc_ms -match '^[0-9.]+$' })
if (!$records.Count) { Write-Host 'Session opened. No complete rows yet.'; return }
$locks = @($records | Where-Object { $_.event -eq 'lock' })
if (!$locks.Count) { Write-Host "Rows $($records.Count). No card lock yet."; return }
$from = [double]$locks[-1].elapsed_s
$rows = @($records | Where-Object { [double]$_.elapsed_s -ge $from })
if($Guided) {
    if(!$rows[0].PSObject.Properties['guide']){throw 'This CSV predates the marker and pen build. Use the standard summary.'}
    function Get-TrackingMedian($values) {
        $numbers=@($values | Where-Object { $_ -ne '' -and $null -ne $_ } | ForEach-Object { [double]$_ } | Sort-Object)
        if(!$numbers.Count){return $null}
        $mid=[math]::Floor($numbers.Count/2)
        if($numbers.Count % 2){return $numbers[$mid]}
        return ($numbers[$mid-1]+$numbers[$mid])/2
    }
    $run=0
    $stage=0
    foreach($r in $rows) {
        if($r.event -eq 'select'){$run++}
        if($r.event -like 'guide_*'){$stage++}
        $r | Add-Member -NotePropertyName run -NotePropertyValue $run
        $r | Add-Member -NotePropertyName stage -NotePropertyValue $stage
    }
    $frames=@($rows | Where-Object { $_.event -in 'frame','press','release' -and $_.mode -in 'pen','bottle','card' })
    foreach($g in ($frames | Group-Object stage,guide | Sort-Object { [double]$_.Group[0].elapsed_s })) {
        $a=@($g.Group)
        $v=@($a | Where-Object { $_.valid -eq 'True' })
        $view=$null -ne $a[0].PSObject.Properties['target_v']
        $pitch=@($a | ForEach-Object { (([double]$_.head_pitch_deg+180)%360)-180 })
        [pscustomobject]@{
            Run=$a[0].run; Step=$a[0].guide; TimeUTC=$a[0].utc
            Frames=$a.Count; Valid=$v.Count; ValidPct=[math]::Round(100*$v.Count/$a.Count,1)
            FPS=Get-TrackingMedian $a.app_fps
            RawXmm=Get-TrackingMedian $v.x_mm; RawYmm=Get-TrackingMedian $v.y_mm
            AdjXmm=Get-TrackingMedian $v.adjusted_x_mm; AdjYmm=Get-TrackingMedian $v.adjusted_y_mm
            AngleDeg=Get-TrackingMedian $v.yaw_deg; TagPx=Get-TrackingMedian $v.marker_px
            Gain=$a[-1].pen_scale
            Phase=$a[0].phase; CameraPitch=Get-TrackingMedian $pitch
            ValidOutsideCenter=if($view){@($v|Where-Object {$_.beyond_center_crop -eq 'True'}).Count}
            NearEdge=if($view){@($a|Where-Object {$_.margin_norm -ne '' -and [double]$_.margin_norm -le .09}).Count}
            Observed=if($view){@($a|Where-Object {$_.target_v -ne ''}).Count}
            HeadHold=if($view){@($a|Where-Object {$_.match -eq 'head_hold'}).Count}
        }
    }
    return
}
Write-Host "Latest lock $($locks[-1].utc) UTC, $($locks[-1].card_mm) mm, locks $($locks.Count)"
$segment=0
foreach ($r in $rows) {
    if ($r.event -in 'phase','select','reset','resume','pause') { $segment++ }
    $r | Add-Member -NotePropertyName segment -NotePropertyValue $segment
}
foreach ($group in ($rows | Group-Object segment,mode,phase | Sort-Object { [double]$_.Group[0].elapsed_s })) {
    $frames = @($group.Group | Where-Object { $_.event -in 'lock','frame','press','release','no_camera' -and $_.mode -ne 'scan' })
    if (!$frames.Count) { continue }
    $mode=$frames[0].mode
    $good = @($frames | Where-Object { $_.valid -eq 'True' })
    $drops=0; $lost=$null; $gaps=@(); $prev=$null; $jumps=@()
    foreach($f in $frames) {
        if($mode -eq 'pen' -and $f.contact -ne 'True') { $lost=$null; $prev=$null; continue }
        if($f.valid -ne 'True') {
            if($null -eq $lost -and $null -ne $prev) { $drops++; $lost=[double]$f.elapsed_s }
        } else {
            if($null -ne $lost) {
                $gaps += [Math]::Round([double]$f.elapsed_s-$lost,3)
                if($mode -eq 'card'){ $jumps += [Math]::Round([double]$f.cut_mm-[double]$prev.cut_mm,2) }
                $lost=$null
            }
            $prev=$f
        }
    }
    $axis = switch ($mode) { 'card' {'cut_mm'} 'pen' {'x_mm'} 'bottle' {'yaw_deg'} }
    $stats = $good | ForEach-Object { [double]$_.$axis } | Measure-Object -Minimum -Maximum
    [pscustomobject]@{
        Segment=$group.Name; Samples=$frames.Count; Valid=$good.Count
        Partial=@($good | Where-Object {$_.match -eq 'partial'}).Count
        Losses=$drops; Unrecovered=($null -ne $lost); InvalidIntervals_s=($gaps -join '/')
        RecoveryCutJump_mm=($jumps -join '/'); Axis=$axis; Min=$stats.Minimum; Max=$stats.Maximum
        Last=if($good.Count){$good[-1].$axis}
        PenDeltaXY_mm=if($mode -eq 'pen' -and $good.Count) {
            "$([double]$good[-1].x_mm-[double]$good[0].x_mm),$([double]$good[-1].y_mm-[double]$good[0].y_mm)"
        }
        LastStatus=$frames[-1].match
    }
}
