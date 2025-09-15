using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public static PlayerController instance;
    public float moveSpeed = 5f;
    public BoxCollider2D moveBound;

    private Bounds bounds;
    private float minX, maxX, minY, maxY;
    private Transform playerTransform;
    

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        playerTransform = GetComponent<Transform>();
    }

    void Start()
    {
        changeBound(moveBound);
    }

    // Update is called once per frame
    void Update()
    {
        Move();
    }

    private void Move()
    {
        //move
        float moveX = Input.GetAxis("Horizontal");
        float moveY = Input.GetAxis("Vertical");

        //clamp position
        float clampedX = Mathf.Clamp(playerTransform.position.x + moveX * moveSpeed * Time.fixedDeltaTime, minX, maxX);
        float clampedY = Mathf.Clamp(playerTransform.position.y + moveY * moveSpeed * Time.fixedDeltaTime, minY, maxY);
        playerTransform.position = new Vector3(clampedX, clampedY, playerTransform.position.z);

        //rotate
        Vector2 movement = new Vector2(moveX, moveY);
        if (movement != Vector2.zero)
        {
            float angle = Mathf.Atan2(moveY, moveX) * Mathf.Rad2Deg;
            playerTransform.rotation = Quaternion.Euler(new Vector3(0, 0, angle - 90));
        }
    }

    public void changeBound(BoxCollider2D newBounds)
    {
        moveBound = newBounds;
        bounds = moveBound.bounds;
        minX = bounds.min.x;
        maxX = bounds.max.x;
        minY = bounds.min.y;
        maxY = bounds.max.y;
    }
}
