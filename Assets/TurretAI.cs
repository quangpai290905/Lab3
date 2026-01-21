using UnityEngine;

public class TurretAI : MonoBehaviour
{
    [Header("Mục tiêu")]
    public Transform playerTransform;
    public PlayerHealth playerHealth; // Tham chiếu thẳng tới script máu

    [Header("Thông số Combat")]
    public float attackRange = 5f;    // Tầm bắn
    public float attackAngle = 10f;   // Góc bắn (chỉ bắn khi nòng súng hướng về Player)
    public float fireRate = 0.5f;     // Tốc độ bắn (giây/viên)
    public int damage = 10;

    private float lastFireTime;

    void Update()
    {
        if (playerTransform == null || playerHealth == null) return;

        // 1. Kiểm tra khoảng cách (Distance)
        float distance = Vector3.Distance(transform.position, playerTransform.position);
        if (distance > attackRange) return; // Xa quá thì thôi

        // 2. Kiểm tra góc nhìn (SignedAngle - Ứng dụng Lab 4)
        Vector3 dirToPlayer = playerTransform.position - transform.position;
        // Tính góc giữa hướng mặt tháp pháo (Forward) và hướng tới Player
        float angle = Vector3.Angle(transform.forward, dirToPlayer);

        //  - Hình dung nón thị giác

        // 3. Logic Bắn
        // Nếu góc lệch nhỏ hơn 10 độ (nghĩa là nòng súng đã chĩa vào Player)
        if (angle < attackAngle)
        {
            // Kiểm tra Cooldown (Tốc độ bắn)
            if (Time.time > lastFireTime + fireRate)
            {
                Shoot();
                lastFireTime = Time.time;
            }
        }
    }

    void Shoot()
    {
        // Gọi hàm trừ máu của Player
        Debug.Log("Bang! Bắn trúng mục tiêu!");
        playerHealth.TakeDamage(damage); 
    }

    // Vẽ Gizmos để dễ chỉnh tầm bắn
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}