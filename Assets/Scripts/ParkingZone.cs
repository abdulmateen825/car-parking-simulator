using UnityEngine;

public class ParkingZone : MonoBehaviour
{
    public GameObject winPanel;
    public TimerSystem timerSystem;
    public ParticleSystem confetti;
    public Animator winPanelAnimator;
    public AudioSource winSound;  
    public AICarController aiCar;      // direct reference

    private bool carInside = false;
    private bool gameWon = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            carInside = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            carInside = false;
    }

    void OnTriggerStay(Collider other)
    {
        if (!carInside) return;
        if (!other.CompareTag("Player")) return;
        if (gameWon) return;

        Bounds zoneBounds = GetComponent<Collider>().bounds;
        Bounds carBounds = other.bounds;

        bool fullyInside =
            zoneBounds.Contains(new Vector3(carBounds.min.x, transform.position.y, carBounds.min.z)) &&
            zoneBounds.Contains(new Vector3(carBounds.max.x, transform.position.y, carBounds.max.z)) &&
            zoneBounds.Contains(new Vector3(carBounds.min.x, transform.position.y, carBounds.max.z)) &&
            zoneBounds.Contains(new Vector3(carBounds.max.x, transform.position.y, carBounds.min.z));

        if (fullyInside)
        {
            gameWon = true;
            if (aiCar != null)
             aiCar.StopAI();

            if (winPanel != null)
                winPanel.SetActive(true);

            if (winPanelAnimator != null)
                winPanelAnimator.SetTrigger("Show");

            if (timerSystem != null)
                timerSystem.StopTimer();

            if (confetti != null)
                confetti.Play();

            if (winSound != null)
                winSound.Play();
        }
    }
}
