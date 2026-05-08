using UnityEngine;

[RequireComponent(typeof(Collider))]
public class PressurePlate : MonoBehaviour
{
    [SerializeField] private SlidingDoor linkedDoor;
    [SerializeField] private Transform visualButton;
    [SerializeField] private LayerMask activationMask = ~0;
    [SerializeField] private float pressedOffset = -0.12f;
    [SerializeField] private float visualSpeed = 8f;

    private Collider activationArea;
    private Vector3 visualReleasedLocalPosition;

    private void Awake()
    {
        activationArea = GetComponent<Collider>();
        activationArea.isTrigger = true;

        if (visualButton == null)
        {
            visualButton = transform;
        }

        visualReleasedLocalPosition = visualButton.localPosition;
    }

    private void Update()
    {
        bool active = HasActivatorInArea();
        if (linkedDoor != null)
        {
            linkedDoor.SetOpen(active);
        }

        Vector3 targetPosition = visualReleasedLocalPosition;
        if (active)
        {
            targetPosition += Vector3.up * pressedOffset;
        }

        visualButton.localPosition = Vector3.Lerp(visualButton.localPosition, targetPosition, visualSpeed * Time.deltaTime);
    }

    private bool HasActivatorInArea()
    {
        Bounds bounds = activationArea.bounds;
        Collider[] hits = Physics.OverlapBox(bounds.center, bounds.extents, transform.rotation, activationMask, QueryTriggerInteraction.Ignore);

        for (int i = 0; i < hits.Length; i++)
        {
            if (GetActivator(hits[i]) != null)
            {
                return true;
            }
        }

        return false;
    }

    private Transform GetActivator(Collider other)
    {
        if (other.GetComponentInParent<CarryableObject>() != null)
        {
            return other.GetComponentInParent<CarryableObject>().transform;
        }

        if (other.GetComponentInParent<CharacterController>() != null)
        {
            return other.GetComponentInParent<CharacterController>().transform;
        }

        return null;
    }
}
