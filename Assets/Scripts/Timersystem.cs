using UnityEngine;
using TMPro;
using System.Collections;

public class TimerSystem : MonoBehaviour
{
    public float timeLeft = 60f;
    public TextMeshProUGUI timerText;
    public GameObject gameOverPanel;
    public Animator gameOverAnimator;
    public AudioSource loseSound;        // direct reference

    private bool running = false;

    void Start()
    {
        StartCoroutine(StartTimer());
    }

    IEnumerator StartTimer()
    {
        running = true;
        while (timeLeft > 0 && running)
        {
            if (timeLeft <= 10)
                timerText.color = new Color(1f, 0.2f, 0.2f);
            else if (timeLeft <= 20)
                timerText.color = new Color(1f, 0.6f, 0f);
            else
                timerText.color = Color.white;

            timerText.text = "Time: " + Mathf.CeilToInt(timeLeft);
            yield return new WaitForSeconds(1f);
            timeLeft--;
        }

        if (running)
        {
            timerText.text = "Time: 0";

            if (gameOverPanel != null)
                gameOverPanel.SetActive(true);

            if (gameOverAnimator != null)
                gameOverAnimator.SetTrigger("ShowGameOver");

            if (loseSound != null)
                loseSound.Play();
        }
    }

    public void StopTimer()
    {
        running = false;
        StopAllCoroutines();
    }
}
