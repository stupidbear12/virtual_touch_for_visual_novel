using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(Renderer))]
public class FitQuadToScreen : MonoBehaviour
{
    public Camera cam;            
    public bool fitHeight = true; 

    void LateUpdate()
    {
        if (cam == null) cam = Camera.main;
        if (cam == null) return;

        
        if (!cam.orthographic) return;

        var rend = GetComponent<Renderer>();
        var mat = Application.isPlaying ? rend.material : rend.sharedMaterial;
        if (mat == null) return;

        var tex = mat.GetTexture("_MainTex") as Texture2D;
        if (tex == null) return;

        float imgAspect = (float)tex.width / tex.height;

        float viewH = cam.orthographicSize * 2f; 
        float viewW = viewH * cam.aspect;        

        float quadW, quadH;
        if (fitHeight)
        {         
            quadH = viewH;
            quadW = quadH * imgAspect;
        }
        else
        {                  
            quadW = viewW;
            quadH = quadW / imgAspect;
        }

        transform.localScale = new Vector3(quadW, quadH, 1f);
        transform.position = new Vector3(0f, 0f, 0f); 
    }
}
