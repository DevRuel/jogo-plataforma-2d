using UnityEngine;

public class Collectible : MonoBehaviour
{
    public int points = 10;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerController>() == null) return;

        if (AudioManager.Instance != null)
            AudioManager.Instance.Play(AudioManager.Instance.coin);

        if (GameManager.Instance != null)
            GameManager.Instance.AddScore(points);

        Destroy(gameObject);
    }
}