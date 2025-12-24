using UnityEngine;
using UnityEngine.EventSystems;
public class ARPinchScale : MonoBehaviour
{
    [Header("Scale Settings")]
    [Tooltip("Minimum allowed scale for this object.")]
    public float minScale = 0.05f;

    [Tooltip("Maximum allowed scale for this object.")]
    public float maxScale = 2.0f;

    [Tooltip("How sensitive the scaling feels.")]
    public float scaleSpeed = 0.01f;

    private float initialDistance;
    private Vector3 initialScale;

    void Update()
    {
        if (Input.touchCount == 2)
        {
            Touch touchZero = Input.GetTouch(0);
            Touch touchOne = Input.GetTouch(1);

            if (touchOne.phase == TouchPhase.Began || touchZero.phase == TouchPhase.Began)
            {
                initialDistance = Vector2.Distance(touchZero.position, touchOne.position);
                initialScale = transform.localScale;
                return;
            }

            float currentDistance = Vector2.Distance(touchZero.position, touchOne.position);
            if (Mathf.Approximately(initialDistance, 0)) return;

            float scaleFactor = (currentDistance / initialDistance);

            Vector3 newScale = initialScale * scaleFactor;
            newScale = ClampVector3(newScale, minScale, maxScale);

            transform.localScale = Vector3.Lerp(transform.localScale, newScale, Time.deltaTime * 8f);
        }
    }

    private Vector3 ClampVector3(Vector3 v, float min, float max)
    {
        return new Vector3(
            Mathf.Clamp(v.x, min, max),
            Mathf.Clamp(v.y, min, max),
            Mathf.Clamp(v.z, min, max)
        );
    }
}
