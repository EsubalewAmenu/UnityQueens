using UnityEngine;
using UnityEngine.UI;

namespace Queens
{
    // Crisp UI shapes without platform-dependent glyphs or bitmap scaling.
    [ExecuteAlways]
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class QueensUiGraphic : MaskableGraphic
    {
        public enum Shape { Rounded,Star,Lock }
        public Shape shape;public float radius=22;
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();var r=rectTransform.rect;
            if(shape==Shape.Star)
            {
                var points=new Vector2[10];
                for(int i=0;i<10;i++){float a=(90+i*36)*Mathf.Deg2Rad;float size=i%2==0?.5f:.23f;points[i]=r.center+new Vector2(Mathf.Cos(a)*r.width*size,Mathf.Sin(a)*r.height*size);}
                Fan(vh,points,r.center);return;
            }
            if(shape==Shape.Lock)
            {
                Quad(vh,new Rect(r.xMin+r.width*.19f,r.yMin+r.height*.08f,r.width*.62f,r.height*.53f));
                for(int i=0;i<16;i++)
                {
                    float a=i*Mathf.PI/16,b=(i+1)*Mathf.PI/16;var c=new Vector2(r.center.x,r.yMin+r.height*.57f);
                    int n=vh.currentVertCount;
                    foreach(var p in new[]{c+new Vector2(Mathf.Cos(a)*r.width*.26f,Mathf.Sin(a)*r.height*.31f),c+new Vector2(Mathf.Cos(b)*r.width*.26f,Mathf.Sin(b)*r.height*.31f),c+new Vector2(Mathf.Cos(b)*r.width*.15f,Mathf.Sin(b)*r.height*.20f),c+new Vector2(Mathf.Cos(a)*r.width*.15f,Mathf.Sin(a)*r.height*.20f)})vh.AddVert(p,color,Vector2.zero);
                    vh.AddTriangle(n,n+1,n+2);vh.AddTriangle(n,n+2,n+3);
                }return;
            }
            float rad=Mathf.Min(radius,Mathf.Min(r.width,r.height)/2);var polygon=new Vector2[28];
            for(int corner=0;corner<4;corner++)
            {
                float angle=corner*90;var center=new Vector2(corner==0||corner==3?r.xMax-rad:r.xMin+rad,corner<2?r.yMax-rad:r.yMin+rad);
                for(int i=0;i<7;i++){float a=(angle+i*15)*Mathf.Deg2Rad;polygon[corner*7+i]=center+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*rad;}
            }
            Fan(vh,polygon,r.center);
        }
        void Fan(VertexHelper vh,Vector2[] polygon,Vector2 center){vh.AddVert(center,color,Vector2.zero);foreach(var p in polygon)vh.AddVert(p,color,Vector2.zero);for(int i=0;i<polygon.Length;i++)vh.AddTriangle(0,i+1,(i+1)%polygon.Length+1);}
        void Quad(VertexHelper vh,Rect r){int n=vh.currentVertCount;foreach(var p in new[]{new Vector2(r.xMin,r.yMin),new Vector2(r.xMax,r.yMin),new Vector2(r.xMax,r.yMax),new Vector2(r.xMin,r.yMax)})vh.AddVert(p,color,Vector2.zero);vh.AddTriangle(n,n+1,n+2);vh.AddTriangle(n,n+2,n+3);}
    }
}
