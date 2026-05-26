using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class NavigationArrow : MonoBehaviour
{
    [Header("References")]
    public Transform car;
    public Transform parkingZone;
    public RectTransform arrowImage;
    public Image arrowImageComponent;
    public TextMeshProUGUI distanceLabel;   // add this

    [Header("Settings")]
    public float hideDistance = 5f;

    void Update()
    {
        if (car == null || parkingZone == null) return;

        PointArrow();
        CheckDistance();
    }

    void PointArrow()
    {
        Vector3 direction = parkingZone.position - car.position;

        Vector3 screenDirection = Camera.main.WorldToScreenPoint(
            car.position + direction.normalized);

        Vector3 screenCenter = new Vector3(
            Screen.width / 2f,
            Screen.height / 2f, 0);

        Vector3 screenDir = screenDirection - screenCenter;

        float angle = Mathf.Atan2(screenDir.y, screenDir.x)
            * Mathf.Rad2Deg - 90f;

        arrowImage.rotation = Quaternion.Euler(0, 0, angle);
    }

    void CheckDistance()
    {
        float distance = Vector3.Distance(
            car.position, parkingZone.position);

        // Update distance label
        if (distanceLabel != null)
        {
            float rounded = Mathf.Round(distance * 10f) / 10f;
            distanceLabel.text = rounded + "m";
        }

        // Hide arrow and label when very close
        if (distance < hideDistance)
        {
            if (arrowImageComponent != null)
                arrowImageComponent.color = new Color(1, 1, 1, 0);

            if (distanceLabel != null)
                distanceLabel.gameObject.SetActive(false);
        }
        else
        {
            float alpha = Mathf.Clamp01((distance - hideDistance) / 10f);

            if (arrowImageComponent != null)
                arrowImageComponent.color = new Color(1, 1, 1, alpha);

            if (distanceLabel != null)
                distanceLabel.gameObject.SetActive(true);
        }
    }

}