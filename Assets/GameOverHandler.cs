using UnityEngine;

public class GameOverHandler : MonoBehaviour
{
    public GameObject gameOverUI; // Kéo Text Game Over vào đây

    void OnEnable()
    {
        // Ông này chỉ quan tâm chuyện sống chết, không quan tâm máu còn bao nhiêu
        PlayerHealth.OnPlayerDeath += HandleDeath;
    }

    void OnDisable()
    {
        PlayerHealth.OnPlayerDeath -= HandleDeath;
    }

    void HandleDeath()
    {
        Debug.Log("💀 GAME LOGIC: Xử lý Game Over...");
        
        // Hiện bảng Game Over
        if (gameOverUI != null)
            gameOverUI.SetActive(true);

        // Có thể thêm Time.timeScale = 0 để dừng game nếu muốn
    }
}