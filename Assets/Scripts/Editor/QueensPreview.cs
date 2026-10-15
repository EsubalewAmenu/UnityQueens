using System;
using System.IO;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Queens.Editor
{
    public static class QueensPreview
    {
        [MenuItem("Tools/Queens/Render Opening Previews")]
        public static void Render()
        {
            var keys=new[]{"Queens.v1.Complete.1","Queens.v1.Complete.2","Queens.v1.Board.1","Queens.v1.Board.2"};
            var existed=new HashSet<string>();var boards=new Dictionary<string,string>();var completions=new Dictionary<string,int>();
            foreach(var key in keys)
            {
                if(PlayerPrefs.HasKey(key))existed.Add(key);
                if(key.Contains("Board"))boards[key]=PlayerPrefs.GetString(key);else completions[key]=PlayerPrefs.GetInt(key);
            }
            int selected=QueensGame.SelectedLevel;
            var property=typeof(QueensGame).GetProperty("SelectedLevel",BindingFlags.Public|BindingFlags.Static);
            Directory.CreateDirectory("Docs/Previews");
            try
            {
                foreach(var key in keys)PlayerPrefs.DeleteKey(key);
                Capture(false,1,"landing");Capture(true,1,"level-1");
                Capture(true,1,"level-1-solved",true);Capture(true,2,"level-2");
            }
            finally
            {
                foreach(var key in keys)
                {
                    if(!existed.Contains(key))PlayerPrefs.DeleteKey(key);
                    else if(key.Contains("Board"))PlayerPrefs.SetString(key,boards[key]);else PlayerPrefs.SetInt(key,completions[key]);
                }
                property.SetValue(null,selected);PlayerPrefs.Save();
            }
        }
        private static void Capture(bool gameplay,int id,string name,bool solve=false)
        {
            typeof(QueensGame).GetProperty("SelectedLevel").SetValue(null,id);
            var root=new GameObject("Preview");var game=root.AddComponent<QueensGame>();
            var cameraObject=new GameObject("Preview Camera");var camera=cameraObject.AddComponent<Camera>();
            var texture=new RenderTexture(1000,1600,24);var previous=RenderTexture.active;
            try
            {
                game.Build(gameplay);
                if(solve)
                {
                    foreach(int cell in game.Puzzle.Level.solution)
                    {
                        string cellName="R"+(cell/game.Puzzle.Level.size+1)+" C"+(cell%game.Puzzle.Level.size+1);
                        var button=Array.Find(root.GetComponentsInChildren<Button>(),b=>b.name==cellName);
                        button.onClick.Invoke();button.onClick.Invoke();
                    }
                    if(!game.Puzzle.Solved||!QueensGame.Unlocked(2))throw new Exception("UI interaction failed to complete and unlock Level 2.");
                }
                var canvas=root.GetComponentInChildren<Canvas>();canvas.renderMode=RenderMode.WorldSpace;
                var rect=canvas.GetComponent<RectTransform>();rect.sizeDelta=new Vector2(1000,1600);rect.position=Vector3.zero;rect.localScale=Vector3.one;
                var safe=rect.Find("Safe area").GetComponent<RectTransform>();safe.anchorMin=Vector2.zero;safe.anchorMax=Vector2.one;safe.offsetMin=safe.offsetMax=Vector2.zero;
                var page=safe.Find("Page").GetComponent<RectTransform>();page.localScale=Vector3.one;
                canvas.GetComponent<CanvasScaler>().enabled=false;canvas.worldCamera=camera;
                camera.transform.position=new Vector3(0,0,-10);camera.orthographic=true;camera.orthographicSize=800;camera.aspect=.625f;
                camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.98f,.97f,.94f);camera.targetTexture=texture;
                // Avoid rendering unrelated scene objects into the previews.
                foreach(var transform in root.GetComponentsInChildren<Transform>())transform.gameObject.layer=5;
                camera.cullingMask=1<<5;
                Canvas.ForceUpdateCanvases();
                foreach(var crown in root.GetComponentsInChildren<CrownGraphic>())
                {
                    crown.Rebuild(CanvasUpdate.PreRender);
                    var mesh=crown.canvasRenderer.GetMesh();
                    if(mesh==null||mesh.vertexCount==0)throw new Exception("A visible crown has no rendered geometry.");
                }
                camera.Render();RenderTexture.active=texture;
                var png=new Texture2D(1000,1600,TextureFormat.RGB24,false);png.ReadPixels(new Rect(0,0,1000,1600),0,0);png.Apply();
                File.WriteAllBytes("Docs/Previews/"+name+".png",png.EncodeToPNG());UnityEngine.Object.DestroyImmediate(png);
                Debug.Log("Rendered Queens "+name);
            }
            finally
            {
                RenderTexture.active=previous;camera.targetTexture=null;texture.Release();UnityEngine.Object.DestroyImmediate(texture);
                UnityEngine.Object.DestroyImmediate(root);UnityEngine.Object.DestroyImmediate(cameraObject);
            }
        }
    }
}
