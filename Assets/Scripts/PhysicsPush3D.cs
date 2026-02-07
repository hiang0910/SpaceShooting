using UnityEngine;

public class PhysicsPush3D : MonoBehaviour
{
    public float forceAmount = 10f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Nhấn phím F để đẩy vật thể về phía trước
        if (Input.GetKeyDown(KeyCode.F))
        {
            // ForceMode.Impulse dùng cho các lực tức thời như cú hích hoặc vụ nổ
            rb.AddForce(Vector3.forward * forceAmount, ForceMode.Impulse);
            Debug.Log(gameObject.name + " đã bị đẩy!");
        }
    }
}