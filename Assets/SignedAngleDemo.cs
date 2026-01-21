using UnityEngine;
using TMPro; // Thư viện cho TextMeshPro

public class SignedAngleDemo : MonoBehaviour
{
    [Header("Setup")]
    public Transform target;        // Kéo vật thể Target vào đây
    public TextMeshProUGUI uiText;  // Kéo UI Text vào đây

    [Header("Settings")]
    public bool rotateToTarget = true; // Tích vào để tự xoay theo
    public float turnSpeed = 100f; // Tốc độ xoay

    void Update()
    {
        if (target == null) return;

        // 1. Tính toán vector hướng tới mục tiêu
        Vector3 targetDir = target.position - transform.position;
        targetDir.y = 0; // Chỉ quan tâm mặt phẳng ngang

        // 2. [QUAN TRỌNG] Tính Signed Angle
        // - from: hướng mặt hiện tại (transform.forward)
        // - to: hướng tới mục tiêu (targetDir)
        // - axis: trục xoay (Vector3.up là trục Y)
        float angle = Vector3.SignedAngle(transform.forward, targetDir, Vector3.up);

        // 3. Hiển thị lên UI
        if (uiText != null)
        {
            uiText.text = $"Góc lệch: {angle:F1}°";
            
            // Đổi màu chữ để dễ nhìn: Trái (Đỏ), Phải (Xanh), Giữa (Trắng)
            if (angle > 5) uiText.color = Color.green;      // Bên Phải
            else if (angle < -5) uiText.color = Color.red; // Bên Trái
            else uiText.color = Color.white;               // Chính giữa
        }

        // 4. Logic Xoay nhân vật (Dựa trên góc lệch)
        // Nếu góc chưa về 0 thì tiếp tục xoay
        if (rotateToTarget)
        {
            // Xoay quanh trục Y (Vector3.up) một lượng nhỏ mỗi khung hình
            // Mathf.Sign(angle) trả về 1 (nếu dương) hoặc -1 (nếu âm) để biết chiều xoay
            if (Mathf.Abs(angle) > 1f) // Chỉ xoay nếu lệch quá 1 độ (tránh rung lắc)
            {
                float rotationStep = Mathf.Sign(angle) * turnSpeed * Time.deltaTime;
                
                // Nếu bước xoay lớn hơn góc lệch còn lại thì xoay vừa đủ thôi (tránh xoay lố)
                if (Mathf.Abs(rotationStep) > Mathf.Abs(angle))
                {
                    rotationStep = angle;
                }
                
                transform.Rotate(Vector3.up, rotationStep);
            }
        }
    }
    
    // Vẽ Gizmos để debug hướng
    void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawRay(transform.position, transform.forward * 3); // Hướng mặt
        
        if (target != null)
        {
            Gizmos.color = Color.yellow;
            Vector3 dir = target.position - transform.position;
            Gizmos.DrawRay(transform.position, dir); // Hướng mục tiêu
        }
    }
}