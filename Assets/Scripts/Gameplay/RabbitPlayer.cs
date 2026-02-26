using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class RabbitPlayer : MonoBehaviour
{
    [SerializeField] private float movementSpeed = 10f;
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float tiltSmoothing = 15f;
    [SerializeField] private Rigidbody2D rb;

    private float horizontalInput;
    private Camera mainCamera;

    private void Start()
    {
        mainCamera = Camera.main;
    }

    private void Update()
    {
        float keyboardInput = Input.GetAxis("Horizontal");
        float tiltInput = Input.acceleration.x;
        float targetInput;

        if (Mathf.Abs(tiltInput) > 0.02f)
        {
            targetInput = tiltInput * 2.5f;
        }
        else
        {
            targetInput = keyboardInput;
        }

        targetInput = Mathf.Clamp(targetInput, -1f, 1f);
        horizontalInput = Mathf.Lerp(horizontalInput, targetInput * movementSpeed, Time.deltaTime * tiltSmoothing);

        HandleScreenWrap();
    }

    private void FixedUpdate()
    {
        Vector2 velocity = rb.linearVelocity;
        velocity.x = horizontalInput;
        rb.linearVelocity = velocity;
    }

    private void HandleScreenWrap()
    {
        Vector3 screenPos = mainCamera.WorldToViewportPoint(transform.position);

        if (screenPos.x > 1.08f)
        {
            Vector3 newPos = new Vector3(-0.05f, screenPos.y, screenPos.z);
            transform.position = mainCamera.ViewportToWorldPoint(newPos);
        }
        else if (screenPos.x < -0.08f)
        {
            Vector3 newPos = new Vector3(1.05f, screenPos.y, screenPos.z);
            transform.position = mainCamera.ViewportToWorldPoint(newPos);
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (rb.linearVelocity.y <= 0.1f)
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y > 0.5f)
                {
                    Vector2 velocity = rb.linearVelocity;
                    velocity.y = jumpForce;
                    rb.linearVelocity = velocity;
                    break;
                }
            }
        }
    }
}