using UnityEngine;
using UnityEngine.UI;

namespace Queens
{
    // A native vector crown avoids platform font/glyph dependencies.
    [ExecuteAlways]
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class CrownGraphic : MaskableGraphic
    {
        public CrownGraphic() { useLegacyMeshGeneration = false; }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();Rect r=rectTransform.rect;
            Vector2[] points={new Vector2(.12f,.28f),new Vector2(.04f,.82f),new Vector2(.30f,.59f),new Vector2(.50f,.97f),new Vector2(.70f,.59f),new Vector2(.96f,.82f),new Vector2(.88f,.28f)};
            Vector2 center=new Vector2(.5f,.40f);
            vh.AddVert(new Vector3(r.xMin+center.x*r.width,r.yMin+center.y*r.height),color,Vector2.zero);
            foreach(var p in points)vh.AddVert(new Vector3(r.xMin+p.x*r.width,r.yMin+p.y*r.height),color,Vector2.zero);
            for(int i=0;i<points.Length;i++)vh.AddTriangle(0,i+1,(i+1)%points.Length+1);
            int start=vh.currentVertCount;
            foreach(var p in new[]{new Vector2(.12f,.08f),new Vector2(.88f,.08f),new Vector2(.88f,.20f),new Vector2(.12f,.20f)})
                vh.AddVert(new Vector3(r.xMin+p.x*r.width,r.yMin+p.y*r.height),color,Vector2.zero);
            vh.AddTriangle(start,start+1,start+2);vh.AddTriangle(start,start+2,start+3);
        }
        protected override void Awake() { base.Awake();raycastTarget=false; }
    }
}
