using UnityEngine;

public class AudioObserver : MonoBehaviour
{
    void OnEnable()
    {
        // Lắng nghe cả 2 sự kiện
        PlayerHealth.OnHealthChanged += PlayHurtSound;
        PlayerHealth.OnPlayerDeath += PlayDeathSound;
    }

    void OnDisable()
    {
        PlayerHealth.OnHealthChanged -= PlayHurtSound;
        PlayerHealth.OnPlayerDeath -= PlayDeathSound;
    }

    void PlayHurtSound(int hp)
    {
        // Ở đây mình dùng Debug.Log mô phỏng tiếng kêu
        // Bạn có thể dùng AudioSource.PlayOneShot() nếu có file âm thanh
        Debug.Log("🔊 AUDIO: Á á á! (Tiếng nhân vật kêu đau)");
    }

    void PlayDeathSound()
    {
        Debug.Log("🔊 AUDIO: Hự... (Tiếng nhân vật ngã xuống)");
    }
}