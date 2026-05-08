using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractor : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Transform holdPoint;

    [Header("Interaction")]
    [SerializeField] private float interactDistance = 3f;
    [SerializeField] private float holdDistance = 2.2f;
    [SerializeField] private float followStrength = 24f;
    [SerializeField] private float maxHoldSpeed = 28f;
    [SerializeField] private LayerMask interactMask = ~0;

    private CarryableObject heldObject;

    public bool IsHoldingObject => heldObject != null;

    private void Awake()
    {
        if (playerCamera == null)
        {
            playerCamera = GetComponentInChildren<Camera>();
        }

        if (holdPoint == null && playerCamera != null)
        {
            GameObject holdPointObject = new GameObject("Hold_Point");
            holdPointObject.transform.SetParent(playerCamera.transform);
            holdPointObject.transform.localPosition = new Vector3(0f, 0f, holdDistance);
            holdPointObject.transform.localRotation = Quaternion.identity;
            holdPoint = holdPointObject.transform;
        }
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            ToggleCarry();
        }

    }

    private void FixedUpdate()
    {
        if (heldObject == null || holdPoint == null)
        {
            return;
        }

        Rigidbody rb = heldObject.Rigidbody;
        Vector3 toTarget = holdPoint.position - rb.position;
        Vector3 desiredVelocity = Vector3.ClampMagnitude(toTarget * followStrength, maxHoldSpeed);
        rb.linearVelocity = desiredVelocity;

        Quaternion targetRotation = Quaternion.LookRotation(transform.forward, Vector3.up);
        rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRotation, 12f * Time.fixedDeltaTime));
    }

    private void ToggleCarry()
    {
        if (heldObject != null)
        {
            DropHeldObject();
            return;
        }

        TryPickUpObject();
    }

    private void TryPickUpObject()
    {
        if (playerCamera == null)
        {
            return;
        }

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        if (!Physics.Raycast(ray, out RaycastHit hit, interactDistance, interactMask, QueryTriggerInteraction.Ignore))
        {
            return;
        }

        CarryableObject carryable = hit.collider.GetComponentInParent<CarryableObject>();
        if (carryable == null || carryable.IsHeld)
        {
            return;
        }

        heldObject = carryable;
        heldObject.PickUp();
    }

    private void DropHeldObject()
    {
        heldObject.Drop();
        heldObject = null;
    }
}
