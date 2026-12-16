using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public int lives = 3;
    public int maxLives = 5;
    public int score = 0;
    public Transform player;
    Vector3 startPos;

    void Awake() { Instance = this; }

    void Start()
    {
        if (player != null) startPos = player.position;
    }

    public void LoseLife()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.Play(AudioManager.Instance.hurt);

        lives--;
        if (lives <= 0)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }
        Respawn();
    }

    public void AddLife()
    {
        if (lives < maxLives) lives++;
    }

    void Respawn()
    {
        player.position = startPos;
        player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
    }

    public void AddScore(int value) { score += value; }
}