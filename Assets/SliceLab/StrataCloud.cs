using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace SliceLab
{
    // Local X spans [-0.30, +0.30] m. The cut begins on the negative-X face.
    public sealed class StrataCloud : MonoBehaviour
    {
        Mesh mesh;
        Material material;
        public int Count { get; private set; }
        public float OffsetM => material.GetFloat("_Offset");

        // Explicit local snapshot only. No mesh, per-station readings or score.
        public DataContext DescribeView()=>new DataContext(
            material?Mathf.Clamp(OffsetM*100,0,DataContext.SpanCm):(float?)null,
            material!=null,material!=null);

        public void SetClippingPlaneOffset(float metres)
        {
            material.SetFloat("_Offset", Mathf.Clamp(metres, 0, .6f));
        }

        // Common source for rendered samples and the section answer key (model metres).
        public static float Horizon(float x,float z,int layer,out float ridge)
        {
            ridge=.041f*Mathf.Sin(14*x+5*z)+.026f*Mathf.Cos(18*z-4*x);
            return (layer-2)*.062f+ridge+.009f*Mathf.Cos(24*x+layer+12*z);
        }

        public void Build()
        {
            var positions = new List<Vector3>();
            var uv = new List<Vector2>();
            var colors = new List<Color>();
            var indices = new List<int>();
            void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color tint, bool dot)
            {
                int k = positions.Count;
                positions.Add(a); positions.Add(b); positions.Add(c); positions.Add(d);
                for (int i=0; i<4; i++) colors.Add(tint);
                if (dot)
                {
                    uv.Add(new Vector2(-1,-1)); uv.Add(new Vector2(1,-1));
                    uv.Add(new Vector2(1,1)); uv.Add(new Vector2(-1,1));
                }
                else for (int i=0; i<4; i++) uv.Add(new Vector2(3,0));
                indices.Add(k); indices.Add(k+1); indices.Add(k+2);
                indices.Add(k); indices.Add(k+2); indices.Add(k+3);
            }

            // Five reproducible horizons sampled at 1 cm spacing, far edge first.
            for (int i=60; i>=0; --i)
            for (int j=22; j>=-22; --j)
            for (int layer=0; layer<5; ++layer)
            {
                float x=(i-30)*.01f, z=j*.01f;
                float y=Horizon(x,z,layer,out float ridge);
                var p = new Vector3(x,y,z);
                var tint = Color.Lerp(new Color(.042f,.18f,.64f,.71f),new Color(.06f,.95f,.75f,.91f),layer*.25f);
                if (layer==4) tint=Color.Lerp(tint,new Color(.75f,1,1,.96f),Mathf.InverseLerp(-.03f,.075f,ridge));
                Quad(p,p,p,p,tint,true);
                Count++;
            }
            void Plane(float z0, float z1, float y0, float y1, float alpha)
            {
                Quad(new Vector3(0,y0,z0), new Vector3(0,y0,z1), new Vector3(0,y1,z1),
                     new Vector3(0,y1,z0), new Color(1f,.42f,.075f,alpha), false);
            }
            Plane(-.24f,.24f,-.22f,.22f,.061f);
            for (int i=-4; i<=4; i++)
            {
                bool rim = Mathf.Abs(i)==4;
                float w=rim?.0015f:.00048f, a=rim?.97f:.24f;
                Plane(i*.06f-w, i*.06f+w,-.22f,.22f,a);
                Plane(-.24f,.24f,i*.055f-w,i*.055f+w,a);
            }
            mesh = new Mesh { name="Layered test cloud", indexFormat=IndexFormat.UInt32 };
            mesh.SetVertices(positions); mesh.SetColors(colors); mesh.SetUVs(0,uv);
            mesh.SetTriangles(indices,0);
            mesh.bounds=new Bounds(Vector3.zero, new Vector3(.65f,.5f,.52f));
            material = new Material(Resources.Load<Shader>("Strata"));
            gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer = gameObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=material;
            renderer.shadowCastingMode=ShadowCastingMode.Off;
            renderer.receiveShadows=false;
        }

        void OnDestroy() { Destroy(mesh); Destroy(material); }
    }
}
