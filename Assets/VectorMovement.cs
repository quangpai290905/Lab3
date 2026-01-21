using UnityEngine;

public class VectorMovement : MonoBehaviour
{
    [Header("Settings")]
    public float speed = 5f;
    public bool isNormalized = true; // Check vào để đi đúng tốc độ

    void Update()
    {
        // 1. Nhận input từ bàn phím (WASD hoặc Mũi tên)
        // GetAxisRaw trả về -1, 0, hoặc 1 (giúp nhân vật dừng ngay lập tức khi thả phím)
        float h = Input.GetAxisRaw("Horizontal"); 
        float v = Input.GetAxisRaw("Vertical");

        // 2. Tạo vector hướng đi
        Vector3 direction = new Vector3(h, 0, v);

        // 3. Xử lý Normalize (Chuẩn hóa)
        // Nếu độ dài vector > 0 (có bấm phím)
        if (direction.magnitude > 0.1f)
        {
            if (isNormalized)
            {
                // Cách 1: Dùng hàm có sẵn (khuyên dùng)
                direction = direction.normalized;
                
                // Giải thích: Nếu bấm W+D => Vector là (1, 0, 1). Độ dài = căn 2 (~1.41)
                // Normalize sẽ chia vector cho độ dài của nó => Về (0.71, 0, 0.71). Độ dài = 1.
            }
        }

        // 4. Di chuyển nhân vật
        // Time.deltaTime giúp di chuyển mượt theo thời gian thực, không phụ thuộc FPS
        transform.Translate(direction * speed * Time.deltaTime);
    }

    // 5. Vẽ Gizmos (Hỗ trợ Debug hướng nhìn trong Scene view)
    void OnDrawGizmos()
    {
        // Chỉ vẽ khi game đang chạy và có input
        if (Application.isPlaying)
        {
            Gizmos.color = Color.yellow;
            // Vẽ tia từ vị trí nhân vật, hướng theo direction input, dài 2m
            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");
            Vector3 dir = new Vector3(h, 0, v).normalized;
            
            Gizmos.DrawRay(transform.position, dir * 2);
        }
    }
}