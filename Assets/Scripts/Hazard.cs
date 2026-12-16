using UnityEngine;

public class Hazard : MonoBehaviour
{
    static float lastHitTime = -10f;
    public float cooldown = 1f;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (Time.time - lastHitTime < cooldown) return;

        lastHitTime = Time.time;
        GameManager.Instance.LoseLife();
    }
}