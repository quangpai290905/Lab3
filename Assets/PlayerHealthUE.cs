using UnityEngine;
using UnityEngine.Events; // Bắt buộc để dùng UnityEvent

public class PlayerHealthUE : MonoBehaviour
{
    // 1. Định nghĩa kiểu Event có tham số int (để gửi số máu)
    // Phải có [System.Serializable] thì mới hiện trong Inspector
    [System.Serializable]
    public class HealthEvent : UnityEvent<int> { }

    // 2. Khai báo biến Event ra Inspector
    [Header("Events Binding")]
    public HealthEvent OnHealthChanged; // Event có tham số
    public UnityEvent OnDeath;          // Event không tham số (cơ bản)

    [Header("Settings")]
    public int maxHealth = 100;
    private int currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
        // Báo cáo máu đầy ngay khi vào game
        OnHealthChanged?.Invoke(currentHealth);
    }

    void Update()
    {
        // Nhấn K để trừ máu (Test)
        if (Input.GetKeyDown(KeyCode.K))
        {
            TakeDamage(20);
        }
    }

    void TakeDamage(int damage)
    {
        if (currentHealth <= 0) return;

        currentHealth -= damage;
        Debug.Log($"Trừ {damage} máu. Còn: {currentHealth}");

        // === PHÁT SỰ KIỆN ===
        // Invoke sẽ gọi tất cả các hàm đã được kéo thả trong Inspector
        OnHealthChanged?.Invoke(currentHealth);

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            OnDeath?.Invoke();
        }
    }
}