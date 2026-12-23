using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace SliceLab
{
    // Head-relative stereo geometry, separate from the downsampled CV preview.
    public sealed partial class GuidePanel:IDisposable
    {
        const float W=1360,H=360;
        readonly List<Vector3> pos=new List<Vector3>(512);
        readonly List<Vector2> uv=new List<Vector2>(512);
        readonly List<Color> colors=new List<Color>(512);
        readonly List<int> ids=new List<int>(768);
        static readonly Color ink=new Color(.006f,.016f,.033f,.965f),mint=new Color(.08f,.91f,.61f),
            warm=new Color(1,.64f,.12f),light=new Color(.77f,.87f,1),line=new Color(.055f,.12f,.19f);
        readonly Mesh mesh;
        readonly Texture2D texture;
        readonly GameObject root;
        readonly Material material;
        readonly string chars;
        string prior;
        public bool Large=true;
        public int Missing {get;private set;}
        public float Smallest {get;private set;}=100;
        public GuidePanel()
        {
            chars=Resources.Load<TextAsset>("GuideChars").text.TrimStart('\uFEFF');
            texture=new Texture2D(2,2,TextureFormat.RGBA32,true,true);
            if(!ImageConversion.LoadImage(texture,Resources.Load<TextAsset>("GuideGlyphs").bytes,true))
                throw new InvalidOperationException("Guide texture failed to load");
            texture.filterMode=FilterMode.Trilinear;
            texture.wrapMode=TextureWrapMode.Clamp;
            root=new GameObject("SliceLab instructions");
            mesh=new Mesh{name="Guide text"};mesh.MarkDynamic();
            root.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=root.AddComponent<MeshRenderer>();
            renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;
            renderer.allowOcclusionWhenDynamic=false;
            material=new Material(Resources.Load<Shader>("GuidePanel")){mainTexture=texture};
            renderer.sharedMaterial=material;
        }
        public void Follow(Transform head)
        {
            float size=Large?.825f:.68f;
            root.transform.SetPositionAndRotation(head.TransformPoint(new Vector3(0,Large?.226f:.204f,1f)),
                head.rotation*Quaternion.Euler(-12,0,0));
            root.transform.localScale=Vector3.one*(size/W);
        }
        void Quad(float x,float y,float w,float h,Color color,int index=-1)
        {
            int k=pos.Count;
            float left=x-W/2,top=H/2-y;
            pos.Add(new Vector3(left,top,0));pos.Add(new Vector3(left+w,top,0));
            pos.Add(new Vector3(left+w,top-h,0));pos.Add(new Vector3(left,top-h,0));
            float u=.025f,v=.975f,d=0;
            if(index>=0)
            {
                u=(index%24+.012f)/24;v=1-(index/24+.012f)/24;d=.976f/24;
            }
            uv.Add(new Vector2(u,v));uv.Add(new Vector2(u+d,v));
            uv.Add(new Vector2(u+d,v-d));uv.Add(new Vector2(u,v-d));
            for(int i=0;i<4;i++)colors.Add(color);
            ids.Add(k);ids.Add(k+1);ids.Add(k+2);ids.Add(k);ids.Add(k+2);ids.Add(k+3);
        }
        static float Advance(char c)=>c==' '?.34f:c<128?(char.IsUpper(c)?.75f:.60f):1.035f;
        void Text(string s,float x,float y,float width,float size,Color color,bool alignRight=false)
        {
            float n=0;foreach(char ch in s)n+=Advance(ch);
            size=Math.Min(size,width/Math.Max(n,1));Smallest=Math.Min(Smallest,size);
            if(alignRight)x+=width-size*n;
            float side=size*1.28f;
            foreach(char ch in s)
            {
                float advance=Advance(ch)*size;
                if(ch!=' ')
                {
                    int glyph=chars.IndexOf(ch);
                    if(glyph<0){Missing++;glyph=chars.IndexOf('?');}
                    Quad(x+(advance-side)/2,y-side/2,side,side,color,1+glyph);
                }
                x+=advance;
            }
        }
        public void Draw(string name,string title,string hint,string nav,string reading,bool ok,float fraction,int count)
        {
            int fill=Mathf.RoundToInt(Mathf.Clamp01(fraction)*100);
            string signature=name+"|"+title+"|"+hint+"|"+nav+"|"+reading+"|"+ok+"|"+fill+"|"+count;
            if(signature==prior)return;
            prior=signature;pos.Clear();uv.Clear();colors.Clear();ids.Clear();
            Quad(0,0,W,H,ink);
            Quad(0,0,10,H,mint);
            Quad(10,0,W-10,8,line);
            if(fill>0)Quad(10,0,(W-10)*fill/100,8,count>0?warm:mint);
            Text(name,46,53,570,46,mint);
            Text(reading,625,53,692,44,ok?mint:warm,true);
            Text(title,44,135,count>0?1070:1270,76,Color.white);
            if(count>0)Text(count+" s",1100,135,212,73,warm,true);
            Text(hint,47,219,1270,53,light);
            Quad(46,265,W-92,3,line);
            Text(nav,46,307,1270,46,Color.white);
            mesh.Clear();mesh.SetVertices(pos);mesh.SetUVs(0,uv);mesh.SetColors(colors);
            mesh.SetTriangles(ids,0,true);
        }
        public void Dispose()
        {
            if(root)root.SetActive(false);
            foreach(var obj in new UnityEngine.Object[]{root,mesh,material,texture})
                if(Application.isPlaying)UnityEngine.Object.Destroy(obj);
                else UnityEngine.Object.DestroyImmediate(obj);
        }
    }
}
