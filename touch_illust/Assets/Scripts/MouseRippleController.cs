using UnityEngine;

public class MouseRippleController : MonoBehaviour
{
    public Renderer targetRenderer;   // Quad의 Mesh Renderer
    public Transform quad;            // 비워두면 targetRenderer.transform 사용
    public Camera cam;                // 비워두면 Main Camera
    public float holdRadius = 0.30f;  // 반경
    public float holdStrength = 0.12f;// 강도

    MaterialPropertyBlock _block;
    static readonly int ID_TouchPos = Shader.PropertyToID("_TouchPos");
    static readonly int ID_TimeFactor = Shader.PropertyToID("_TimeFactor");
    static readonly int ID_Radius = Shader.PropertyToID("_Radius");
    static readonly int ID_Strength = Shader.PropertyToID("_Strength");

    void Awake()
    {
        if (!cam) cam = Camera.main;
        if (!quad && targetRenderer) quad = targetRenderer.transform;
        _block = new MaterialPropertyBlock();
    }

    void Update()
    {
        if (!cam || !targetRenderer || !quad) return;

        // 파동 시간 진행 (계속 움직이게)
        targetRenderer.GetPropertyBlock(_block);
        _block.SetFloat(ID_TimeFactor, Time.time * 2f);

        // 화면→Quad 평면 교차 → 로컬좌표(-0.5~0.5) → UV(0~1)
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        Plane plane = new Plane(quad.forward, quad.position);
        if (plane.Raycast(ray, out float dist))
        {
            Vector3 local = quad.InverseTransformPoint(ray.GetPoint(dist));
            float u = Mathf.Clamp01(local.x + 0.5f);
            float v = Mathf.Clamp01(local.y + 0.5f);

            _block.SetVector(ID_TouchPos, new Vector4(u, v, 0, 0));
            _block.SetFloat(ID_Radius, holdRadius);
            _block.SetFloat(ID_Strength, holdStrength);
        }
        else
        {
            _block.SetFloat(ID_Strength, 0f); // 화면 밖이면 끔
        }

        targetRenderer.SetPropertyBlock(_block);
    }
}
