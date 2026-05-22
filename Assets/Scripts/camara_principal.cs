using UnityEngine;

[RequireComponent(typeof(Camera))]
public class IsometricCamera : MonoBehaviour
{
    [Header("Target")]
    public string targetTag = "Ness";

    [Header("Movement")]
    public float smoothSpeed = 5f;

    [Header("Offset")]
    public float height = 16f;
    public float distance = 600f;

    [Header("Zoom")]
    [Range(50f, 300f)]
    public float zoom = 100f;

    private Transform target;
    private Camera cam;
    private Vector3 fixedOffset;

    void Awake()
    {
        cam = GetComponent<Camera>();
        cam.orthographic = true;
        cam.nearClipPlane = -1000;
    }

    void Start()
    {
        // Rotación fija isométrica
        transform.rotation = Quaternion.Euler(30f, 45f, 0f);

        // Calcular offset fijo basado en esa rotación
        fixedOffset = transform.rotation * new Vector3(0, 0, -distance);
        fixedOffset += Vector3.up * height;

        BuscarObjetivo();
    }

    void LateUpdate()
    {
        if (target == null)
        {
            BuscarObjetivo();
            if (target == null) return;
        }

        cam.orthographicSize = zoom;

        // Solo seguir en X y Z (no en Y)
        Vector3 targetPosition = target.position;

        Vector3 desiredPosition = new Vector3(
            targetPosition.x,
            0f,
            targetPosition.z
        ) + fixedOffset;

        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
    }

    void BuscarObjetivo()
    {
        GameObject obj = GameObject.FindGameObjectWithTag(targetTag);
        if (obj != null)
            target = obj.transform;
    }
}
