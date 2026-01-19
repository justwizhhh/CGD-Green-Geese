using UnityEngine;

public class BillboardObject : MonoBehaviour
{
    private Camera cam;
    private SpriteRenderer mesh;

    private void Awake()
    {
        cam = FindFirstObjectByType<Camera>();
        mesh = GetComponentInChildren<SpriteRenderer>();
    }

    private void Update()
    {
        mesh.transform.LookAt(cam.transform.position);
    }
}
