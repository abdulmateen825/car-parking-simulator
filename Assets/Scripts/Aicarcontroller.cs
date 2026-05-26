using UnityEngine;
using UnityEngine.AI;

public class AICarController : MonoBehaviour
{
    [Header("References")]
    public Transform[] waypoints;
    public Transform parkingZone;
    public GameObject playerLosePanel;
    public TimerSystem timerSystem;
    public AudioSource reachSound;

    [Header("Settings")]
    public float waypointDistance = 2f;
    public float parkingDistance = 2.5f; // Slightly increased for safety across various spots
    public float minSpeed = 2f;
    public float maxSpeed = 5f;

    private NavMeshAgent agent;
    private int currentWaypoint = 0;
    private bool hasParked = false;
    private bool gameOver = false;
    private bool headingToParking = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = Random.Range(minSpeed, maxSpeed);

        if (waypoints.Length > 0)
            GoToNextWaypoint();
        else if (parkingZone != null)
            GoToParking();
    }

    void Update()
    {
        if (hasParked || gameOver) return;

        // Waypoint Navigation logic
        if (!agent.pathPending && agent.remainingDistance < waypointDistance)
        {
            if (!headingToParking && currentWaypoint < waypoints.Length)
            {
                currentWaypoint++;

                if (currentWaypoint >= waypoints.Length)
                    GoToParking();
                else
                    GoToNextWaypoint();
            }
        }

        CheckIfParked();
    }

    void GoToNextWaypoint()
    {
        if (currentWaypoint >= waypoints.Length) return;
        agent.SetDestination(waypoints[currentWaypoint].position);
    }

    void GoToParking()
    {
        headingToParking = true;
        if (parkingZone != null)
        {
            agent.SetDestination(parkingZone.position);
            // Sync NavMesh stopping distance with script settings
            agent.stoppingDistance = parkingDistance - 0.2f; 
        }
    }

    void CheckIfParked()
    {
        if (!headingToParking || parkingZone == null) return;

        // FIX 1: Calculate distance ignoring the Y height (curbs/slopes)
        Vector3 carPosFlat = new Vector3(transform.position.x, 0, transform.position.z);
        Vector3 spotPosFlat = new Vector3(parkingZone.position.x, 0, parkingZone.position.z);
        float flatDistance = Vector3.Distance(carPosFlat, spotPosFlat);

        // FIX 2: Check if the flat distance is met OR if the agent has reached its path end and stopped
        if (flatDistance < parkingDistance || (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance))
        {
            hasParked = true;
            agent.isStopped = true;
            AIWins();
        }
    }

    void AIWins()
    {
        if (timerSystem != null)
            timerSystem.StopTimer();

        if (playerLosePanel != null)
            playerLosePanel.SetActive(true);

        if (reachSound != null)
            reachSound.Play();
    }

    public void StopAI()
    {
        gameOver = true;
        if (agent != null)
            agent.isStopped = true;
    }
}