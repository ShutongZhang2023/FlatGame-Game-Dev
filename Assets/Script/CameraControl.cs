using UnityEngine;

public class CameraControl : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public static CameraControl instance;
    private Transform cameraTransform;
    public BoxCollider2D cameraBounds;

    private float halfHeight;
    private float halfWidth;
    private Bounds bounds;
    private float minX, maxX, minY, maxY;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        cameraTransform = GetComponent<Transform>();
    }
    void Start()
    {
        Camera camera = GetComponent<Camera>();
        halfHeight = camera.orthographicSize;
        halfWidth = halfHeight * camera.aspect;

        changeBound(cameraBounds);
    }
    private void LateUpdate()
    {
        float clampedX = Mathf.Clamp(PlayerController.instance.transform.position.x, minX, maxX);
        float clampedY = Mathf.Clamp(PlayerController.instance.transform.position.y, minY, maxY);
        cameraTransform.position = new Vector3(clampedX, clampedY, cameraTransform.position.z);
    }

    public void changeBound(BoxCollider2D newBounds) {
        cameraBounds = newBounds;
        bounds = cameraBounds.bounds;
        minX = bounds.min.x + halfWidth;
        maxX = bounds.max.x - halfWidth;
        minY = bounds.min.y + halfHeight;
        maxY = bounds.max.y - halfHeight;
    }
}
