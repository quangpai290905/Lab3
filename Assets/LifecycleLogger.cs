using UnityEngine;

public class LifecycleLogger : MonoBehaviour
{
    void Awake() => Debug.Log("1. Awake");
    
    void OnEnable() => Debug.Log("2. OnEnable");
    
    void Start() => Debug.Log("3. Start");
    
    void FixedUpdate() 
    {
        // Log này chạy rất nhiều lần, cẩn thận spam console
        // Debug.Log("FixedUpdate (Physics)"); 
    }

    void Update() 
    {
        // Debug.Log("Update (Frame)");
    }

    void LateUpdate() 
    {
        // Debug.Log("LateUpdate (Post-Frame)");
    }

    void OnDisable() => Debug.Log("4. OnDisable");
    
    void OnDestroy() => Debug.Log("5. OnDestroy");
}