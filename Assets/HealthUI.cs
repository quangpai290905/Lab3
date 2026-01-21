using UnityEngine;
using TMPro;

public class HealthUI : MonoBehaviour
{
    private TextMeshProUGUI hpText;

    void Awake()
    {
        hpText = GetComponent<TextMeshProUGUI>();
    }

    // --- LƯU Ý CHO LAB 6 ---
    // Vì Lab 6 dùng UnityEvent (kéo thả trong Inspector), 
    // nên ta KHÔNG CẦN đăng ký code (OnEnable/OnDisable) ở đây nữa.
    // Mình đã comment lại (hoặc bạn có thể xóa đi).
    
    /*
    void OnEnable()
    {
        PlayerHealth.OnHealthChanged += UpdateHP; 
    }

    void OnDisable()
    {
        PlayerHealth.OnHealthChanged -= UpdateHP; 
    }
    */

    // --- QUAN TRỌNG NHẤT ---
    // Phải thêm chữ 'public' ở đầu thì Inspector mới tìm thấy hàm này
    public void UpdateHP(int newHealth)
    {
        // Kiểm tra an toàn phòng trường hợp Text chưa kịp lấy
        if (hpText == null) hpText = GetComponent<TextMeshProUGUI>();

        hpText.text = $"HP: {newHealth}";
        
        // Đổi màu máu
        if (newHealth < 30) hpText.color = Color.red;
        else hpText.color = Color.green;
    }
}