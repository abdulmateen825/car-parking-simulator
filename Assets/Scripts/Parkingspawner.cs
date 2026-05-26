using UnityEngine;

public class ParkingSpawner : MonoBehaviour
{
    public GameObject parkingZone;
    public GameObject parkingMarking;
    public Transform[] spawnPoints;

    void Start()
    {
        SpawnAtRandom();
    }

    void SpawnAtRandom()
    {
        if (spawnPoints.Length == 0) return;

        int randomIndex = Random.Range(0, spawnPoints.Length);
        Transform selectedSpawn = spawnPoints[randomIndex];

        // Move trigger zone
        parkingZone.transform.position = selectedSpawn.position;
        parkingZone.transform.rotation = selectedSpawn.rotation;

        // Move visual marking to same spot
        if (parkingMarking != null)
        {
            parkingMarking.transform.position = selectedSpawn.position;
            parkingMarking.transform.rotation = selectedSpawn.rotation;
        }
    }
}