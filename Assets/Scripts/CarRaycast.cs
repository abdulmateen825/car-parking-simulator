using UnityEngine;
using TMPro;

public class CarRaycast : MonoBehaviour
{
    [Header("Raycast Settings")]
    public float rayDistance = 5f;

    [Header("UI")]
    public TextMeshProUGUI warningText;
    public TextMeshProUGUI distanceText;
    public GameObject warningPanel;

    [Header("Parking Zone")]
    public Transform parkingZone;

    private bool showingWarning = false;

    void Update()
    {
        // Reset warning every frame
        showingWarning = false;

        CheckFront();
        CheckBack();
        ShowParkingDistance();

        // Only show panel if something triggered warning this frame
        if (warningPanel != null)
            warningPanel.SetActive(showingWarning);
    }

    void CheckFront()
    {
        RaycastHit hit;
        Vector3 frontOrigin = transform.position + transform.forward * 1f;

        if (Physics.Raycast(frontOrigin, transform.forward, out hit, rayDistance))
        {
            // Ignore car itself, ground, parking zone
            if (hit.collider.CompareTag("Player")) return;
            if (hit.collider.CompareTag("Ground")) return;
            if (hit.collider.CompareTag("ParkingZone")) return;

            float distance = Mathf.Round(hit.distance * 10f) / 10f;

            if (warningText != null)
                warningText.text = "OBSTACLE AHEAD  " + distance + "m";

            showingWarning = true;
        }
    }

    void CheckBack()
    {
        RaycastHit hit;
        Vector3 backOrigin = transform.position - transform.forward * 1f;

        if (Physics.Raycast(backOrigin, -transform.forward, out hit, rayDistance))
        {
            if (hit.collider.CompareTag("Player")) return;
            if (hit.collider.CompareTag("Ground")) return;
            if (hit.collider.CompareTag("ParkingZone")) return;

            float distance = Mathf.Round(hit.distance * 10f) / 10f;

            if (warningText != null)
                warningText.text = "OBSTACLE BEHIND  " + distance + "m";

            showingWarning = true;
        }
    }

    void ShowParkingDistance()
    {
        if (parkingZone == null) return;
        if (distanceText == null) return;

        float dist = Vector3.Distance(transform.position, parkingZone.position);
        dist = Mathf.Round(dist * 10f) / 10f;
        distanceText.text = "Parking: " + dist + "m";
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position + transform.forward * 1f, transform.forward * rayDistance);

        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(transform.position - transform.forward * 1f, -transform.forward * rayDistance);
    }
}