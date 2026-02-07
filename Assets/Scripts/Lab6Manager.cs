using UnityEngine;

public class Lab6Manager : MonoBehaviour
{
    // Hàm này chạy khi đâm vào vật cứng (Collision)
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name.Contains("Collision"))
        {
            Debug.Log("==> ĐÃ VA CHẠM: Quả cầu bị chặn lại bởi " + collision.gameObject.name);
        }
    }

    // Hàm này chạy khi đi xuyên qua vùng cảm biến (Trigger)
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name.Contains("Trigger"))
        {
            Debug.Log("==> ĐÃ KÍCH HOẠT: Quả cầu đi xuyên qua " + other.gameObject.name);
        }
    }
}