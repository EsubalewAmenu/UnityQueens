using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Queens
{
    /// <summary>Paints from an empty starting cell, erases from an X. A complete pointer stroke is one undo action.</summary>
    public sealed class QueensBoardDrag : MonoBehaviour
    {
        private QueensPuzzle puzzle;
        private Action changed;
        private Func<bool> allowed;
        private float span;
        private int? pointer;
        private Vector2 previous;
        private bool erase;
        public void Configure(QueensPuzzle puzzle,float span,Func<bool> allowed,Action changed)
        {this.puzzle=puzzle;this.span=span;this.allowed=allowed;this.changed=changed;}
        public void Begin(int pointerId,Vector2 pressPosition,Vector2 position,Camera camera)
        {
            if(pointer.HasValue||puzzle==null||!allowed())return;
            if(!Local(pressPosition,camera,out previous))return;
            pointer=pointerId;puzzle.BeginMarkStroke();
            int start=CellAt(previous);erase=start>=0&&puzzle.Cells[start]==1;
            bool marked=Apply(start);
            if(marked)changed();
            Move(pointerId,position,camera);
        }
        public void Move(int pointerId,Vector2 screenPosition,Camera camera)
        {
            if(pointer!=pointerId)return;
            if(!allowed()){End(pointerId);return;}
            Vector2 current;if(!Local(screenPosition,camera,out current))return;
            // Sampling below half a cell handles fast moves that skip pointer-enter events.
            float distance=Mathf.Max(Mathf.Abs(current.x-previous.x),Mathf.Abs(current.y-previous.y));
            int steps=Mathf.Clamp(Mathf.CeilToInt(distance/(span/puzzle.Level.size*.25f)),1,4096);
            bool marked=false;
            for(int i=1;i<=steps;i++)marked|=Apply(CellAt(Vector2.Lerp(previous,current,(float)i/steps)));
            previous=current;if(marked)changed();
        }
        public void End(int pointerId)
        {
            if(pointer!=pointerId)return;
            puzzle.EndMarkStroke();pointer=null;
        }
        private bool Apply(int cell)=>erase?puzzle.EraseMark(cell):puzzle.MarkEmpty(cell);
        private bool Local(Vector2 screen,Camera camera,out Vector2 local)
            =>RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform,screen,camera,out local);
        private int CellAt(Vector2 point)
        {
            float half=span/2;
            if(point.x< -half||point.x>=half||point.y>half||point.y<= -half)return -1;
            int n=puzzle.Level.size;
            int col=Mathf.FloorToInt((point.x+half)/span*n);
            int row=Mathf.FloorToInt((half-point.y)/span*n);
            return row*n+col;
        }
        public void Cancel(){if(pointer.HasValue)End(pointer.Value);}
        private void OnDisable(){Cancel();}
    }
}
