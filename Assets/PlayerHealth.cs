using UnityEngine;
using System; // Bắt buộc để dùng Action

public class PlayerHealth : MonoBehaviour
{
    // === KHAI BÁO EVENT ===
    // Action<int>: Sự kiện có gửi kèm 1 số nguyên (máu hiện tại)
    public static event Action<int> OnHealthChanged;
    
    // Action: Sự kiện không gửi kèm dữ liệu (chỉ báo tin chết)
    public static event Action OnPlayerDeath;

    [Header("Settings")]
    public int maxHealth = 100;
    private int currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
        // Phát tin ngay khi vào game để UI cập nhật số 100
        OnHealthChanged?.Invoke(currentHealth);
    }

    void Update()
    {
        // Nhấn H để tự làm đau mình (Test)
        if (Input.GetKeyDown(KeyCode.H))
        {
            TakeDamage(10);
        }
    }

    public void TakeDamage(int damage)
    {
        if (currentHealth <= 0) return; // Chết rồi thì thôi

        currentHealth -= damage;
        Debug.Log($"Player bị đánh! Máu còn: {currentHealth}");

        // 1. PHÁT SỰ KIỆN THAY ĐỔI MÁU
        // Dấu ? nghĩa là: Nếu có ai đang lắng nghe thì mới gọi (tránh lỗi null)
        OnHealthChanged?.Invoke(currentHealth);

        // 2. KIỂM TRA CHẾT
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            // Phát sự kiện chết
            OnPlayerDeath?.Invoke();
        }
    }
}