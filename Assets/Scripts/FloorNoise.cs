using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FloorNoise : MonoBehaviour
{
    [SerializeField] Image noiseImage;
    [SerializeField] TextMeshProUGUI noiseText;

    [Tooltip("Gol = se găsește automat Timer-ul din scenă.")]
    [SerializeField] Timer timer;

    void Start()
    {
        if (timer == null)
            timer = FindAnyObjectByType<Timer>(FindObjectsInactive.Include);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Item"))
        {
            Debug.Log("Item " + collision.gameObject.name + " collided with floor");
            noiseImage.fillAmount += 0.05f;
            noiseText.text = "Noise level: " + noiseImage.fillAmount.ToString() + "%";

            if (noiseImage.fillAmount >= 0.999f)
                EndGame();
        }
    }

    private void EndGame()
    {
        if (timer == null || !timer.enabled) return;
        Debug.Log("Prea mult zgomot! Jocul s-a terminat.");
        timer.time = 0f;
    }
}