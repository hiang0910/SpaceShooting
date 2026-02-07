using UnityEngine;

public class PlayerController3D : MonoBehaviour
{
    public float moveSpeed = 5.0f;
    public float rotateSpeed = 100.0f;
    private CharacterController controller;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // 1. Xoay nhân vật bằng phím Trái/Phải (A/D)
        float rotation = Input.GetAxis("Horizontal") * rotateSpeed * Time.deltaTime;
        transform.Rotate(0, rotation, 0);

        // 2. Di chuyển tiến/lùi bằng phím Lên/Xuống (W/S)
        Vector3 forward = transform.TransformDirection(Vector3.forward);
        float curSpeed = moveSpeed * Input.GetAxis("Vertical");

        // SimpleMove tự động áp dụng trọng lực, bạn không cần lo nhân vật bay lên trời
        controller.SimpleMove(forward * curSpeed);
    }
}