using UnityEngine;

public class TurretRotator : MonoBehaviour
{
    [Header("Cài đặt")]
    public Transform target;        // Kéo vật thể Target vào đây
    public float rotateSpeed = 5f;  // Tốc độ xoay (chỉ dùng cho chế độ Mượt)
    
    [Header("Chế độ")]
    public bool useSmooth = true;   // Tích vào để xoay mượt, bỏ tích để xoay cứng

    void Update()
    {
        // Nếu không có target thì không làm gì cả
        if (target == null) return;

        // 1. Tính toán vector hướng từ Tháp pháo tới Mục tiêu
        Vector3 direction = target.position - transform.position;
        
        // Mẹo: Đặt y = 0 để tháp pháo chỉ xoay ngang mặt đất, không bị ngửa lên trời
        direction.y = 0; 

        // Kiểm tra vector có độ dài > 0 để tránh lỗi
        if (direction != Vector3.zero)
        {
            if (useSmooth)
            {
                // === CHẾ ĐỘ 1: XOAY MƯỢT (Quaternion.Slerp) ===
                
                // Bước A: Tính góc quay đích (Target Rotation) mà ta muốn hướng tới
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                
                // Bước B: Dùng Slerp (Spherical Linear Interpolation) để xoay từ từ
                // Tham số thứ 3 là tốc độ xoay (càng lớn càng nhanh)
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotateSpeed * Time.deltaTime);
            }
            else
            {
                // === CHẾ ĐỘ 2: XOAY CỨNG (LookAt) ===
                
                // Tạo một vị trí ảo có cùng độ cao với tháp pháo để LookAt không bị lệch trục
                Vector3 lookPos = new Vector3(target.position.x, transform.position.y, target.position.z);
                
                // Hàm này ép vật thể nhìn ngay lập tức vào vị trí lookPos
                transform.LookAt(lookPos);
            }
        }
    }
}