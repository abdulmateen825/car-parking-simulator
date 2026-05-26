using UnityEngine;
using UnityEngine.EventSystems;

public class SteeringWheel : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler
{
    public CarController carController;
    public RectTransform wheelImage;

    private float maxRotation = 120f;
    private float currentAngle = 0f;
    private Vector2 centerPoint;
    private bool isDragging = false;

    public void OnPointerDown(PointerEventData data)
    {
        isDragging = true;
        centerPoint = RectTransformUtility.WorldToScreenPoint(null, wheelImage.position);
    }

    public void OnDrag(PointerEventData data)
    {
        Vector2 direction = data.position - centerPoint;
        float angle = Mathf.Atan2(direction.x, direction.y) * Mathf.Rad2Deg;
        currentAngle = Mathf.Clamp(angle, -maxRotation, maxRotation);
        wheelImage.rotation = Quaternion.Euler(0, 0, -currentAngle);

        if (currentAngle > 10f)
        {
            carController.SetRight(true);
            carController.SetLeft(false);
        }
        else if (currentAngle < -10f)
        {
            carController.SetLeft(true);
            carController.SetRight(false);
        }
        else
        {
            carController.SetLeft(false);
            carController.SetRight(false);
        }
    }

    public void OnPointerUp(PointerEventData data)
    {
        isDragging = false;
        currentAngle = 0f;
        wheelImage.rotation = Quaternion.Euler(0, 0, 0);
        carController.SetLeft(false);
        carController.SetRight(false);
    }
}