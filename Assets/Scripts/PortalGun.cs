using UnityEngine;
using UnityEngine.InputSystem;

public class PortalGun : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Portal bluePortal;
    [SerializeField] private Portal orangePortal;
    [SerializeField] private float maxPlaceDistance = 40f;
    [SerializeField] private float minPortalDistance = 1.25f;
    [SerializeField] private float blockerCheckRadius = 0.75f;
    [SerializeField] private float wallNormalLimit = 0.65f;
    [SerializeField] private LayerMask placementMask = ~0;

    private void Awake()
    {
        if (playerCamera == null)
        {
            playerCamera = GetComponentInChildren<Camera>();
        }
    }

    private void Update()
    {
        if (Mouse.current == null || playerCamera == null || Cursor.lockState != CursorLockMode.Locked)
        {
            return;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            TryPlacePortal(bluePortal);
        }

        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            TryPlacePortal(orangePortal);
        }
    }

    private void TryPlacePortal(Portal portal)
    {
        if (portal == null)
        {
            return;
        }

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        if (!Physics.Raycast(ray, out RaycastHit hit, maxPlaceDistance, placementMask, QueryTriggerInteraction.Ignore))
        {
            return;
        }

        if (!IsValidPortalSurface(hit))
        {
            return;
        }

        Vector3 position = hit.point + hit.normal * 0.04f;
        if (IsInsidePortalBlocker(position))
        {
            return;
        }

        if (!IsFarEnoughFromLinkedPortal(portal, position))
        {
            return;
        }

        Quaternion rotation = Quaternion.LookRotation(hit.normal, Vector3.up);
        portal.Place(position, rotation);
    }

    private bool IsFarEnoughFromLinkedPortal(Portal portal, Vector3 position)
    {
        Portal otherPortal = portal == bluePortal ? orangePortal : bluePortal;
        if (otherPortal == null || !otherPortal.IsPlaced)
        {
            return true;
        }

        return Vector3.Distance(position, otherPortal.transform.position) >= minPortalDistance;
    }

    private bool IsInsidePortalBlocker(Vector3 position)
    {
        Collider[] hits = Physics.OverlapSphere(position, blockerCheckRadius, ~0, QueryTriggerInteraction.Collide);
        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i].GetComponentInParent<PortalBlocker>() != null)
            {
                return true;
            }
        }

        return false;
    }

    private bool IsValidPortalSurface(RaycastHit hit)
    {
        if (Mathf.Abs(Vector3.Dot(hit.normal, Vector3.up)) > wallNormalLimit)
        {
            return false;
        }

        if (hit.collider.GetComponentInParent<CarryableObject>() != null)
        {
            return false;
        }

        if (hit.collider.GetComponentInParent<CharacterController>() != null)
        {
            return false;
        }

        if (hit.collider.GetComponentInParent<PressurePlate>() != null)
        {
            return false;
        }

        if (hit.collider.GetComponentInParent<SlidingDoor>() != null)
        {
            return false;
        }

        if (hit.collider.GetComponentInParent<PortalBlocker>() != null)
        {
            return false;
        }

        return true;
    }
}
