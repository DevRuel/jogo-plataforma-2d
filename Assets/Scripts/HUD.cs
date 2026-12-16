using UnityEngine;
using TMPro;

public class HUD : MonoBehaviour
{
    public TextMeshProUGUI pointsText;
    public TextMeshProUGUI livesText;

    void Update()
    {
        if (GameManager.Instance == null) return;
        pointsText.text = "Pontos: " + GameManager.Instance.score;
        livesText.text = "Vidas: " + GameManager.Instance.lives;
    }
}