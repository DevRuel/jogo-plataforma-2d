using UnityEngine;

public class HeartPickup : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerController>() == null) return;

        if (AudioManager.Instance != null)
            AudioManager.Instance.Play(AudioManager.Instance.coin);

        if (GameManager.Instance != null)
            GameManager.Instance.AddLife();

        Destroy(gameObject);
    }
}