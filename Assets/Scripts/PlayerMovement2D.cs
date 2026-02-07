using UnityEngine;

public class PlayerMovement2D : MonoBehaviour
{
    public float moveSpeed = 8f;
    public float jumpForce = 12f;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        // Giữ cho nhân vật không bị đổ ngã khi va chạm
        rb.freezeRotation = true;
    }

    void Update()
    {
        // 1. Di chuyển trái phải
        float moveInput = Input.GetAxisRaw("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

        // 2. Nhảy (Kiểm tra nếu vận tốc y gần bằng 0 thì cho nhảy)
        if (Input.GetButtonDown("Jump") && Mathf.Abs(rb.linearVelocity.y) < 0.01f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }
}