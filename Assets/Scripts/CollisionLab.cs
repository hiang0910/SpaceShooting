using UnityEngine;

public class CollisionLab : MonoBehaviour
{
    // 1. Hàm này chạy khi va chạm với vật cứng (Không tích Is Trigger)
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Kiểm tra xem vật đụng trúng có tên là "Wall" không
        if (collision.gameObject.name == "Wall")
        {
            Debug.Log("Cốp! Đau quá. Đã va vào tường.");
            
            // (Tùy chọn) Đổi màu Player sang đỏ để báo hiệu đau
            GetComponent<SpriteRenderer>().color = Color.red;
        }
    }

    // 2. Hàm này chạy khi đi xuyên qua vật ảo (Có tích Is Trigger)
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Kiểm tra xem vật đi xuyên qua có tên là "Coin" không
        if (other.gameObject.name == "Coin")
        {
            Debug.Log("Ting ting! Đã nhặt được tiền.");
            
            // Phá hủy đồng xu (biến mất khỏi game)
            Destroy(other.gameObject);
        }
    }
}