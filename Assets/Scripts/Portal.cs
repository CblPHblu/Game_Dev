using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Portal : MonoBehaviour
{
    [SerializeField] private Portal linkedPortal;
    [SerializeField] private float exitOffset = 1.25f;
    [SerializeField] private float cooldown = 0.35f;

    private Collider portalCollider;

    public bool IsPlaced { get; private set; }
    public Portal LinkedPortal
    {
        get => linkedPortal;
        set => linkedPortal = value;
    }

    private void Awake()
    {
        portalCollider = GetComponent<Collider>();
        portalCollider.isTrigger = true;
    }

    public void Place(Vector3 position, Quaternion rotation)
    {
        transform.SetPositionAndRotation(position, rotation);
        IsPlaced = true;
        gameObject.SetActive(true);
    }

    private void Update()
    {
        if (!IsPlaced || linkedPortal == null || !linkedPortal.IsPlaced)
        {
            return;
        }

        Bounds bounds = portalCollider.bounds;
        Collider[] hits = Physics.OverlapBox(bounds.center, bounds.extents, transform.rotation, ~0, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < hits.Length; i++)
        {
            TryTeleport(hits[i]);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        TryTeleport(other);
    }

    private void TryTeleport(Collider other)
    {
        if (!IsPlaced || linkedPortal == null || !linkedPortal.IsPlaced)
        {
            return;
        }

        CharacterController characterController = other.GetComponentInParent<CharacterController>();
        if (characterController != null)
        {
            TeleportPlayer(characterController.gameObject);
            return;
        }

        Rigidbody rigidbody = other.attachedRigidbody;
        if (rigidbody != null)
        {
            TeleportRigidbody(rigidbody);
        }
    }

    private void TeleportPlayer(GameObject player)
    {
        Teleportable teleportable = GetOrAddTeleportable(player);
        if (!teleportable.CanUsePortal(this))
        {
            return;
        }

        FirstPersonController controller = player.GetComponent<FirstPersonController>();
        if (controller == null)
        {
            return;
        }

        Vector3 newPosition = TransformPosition(player.transform.position);
        Quaternion newRotation = TransformRotation(player.transform.rotation);
        Vector3 newVelocity = TransformDirection(controller.CurrentVelocity);

        controller.TeleportTo(newPosition, newRotation, newVelocity);
        teleportable.BlockPortal(linkedPortal, cooldown);
    }

    private void TeleportRigidbody(Rigidbody rb)
    {
        Teleportable teleportable = GetOrAddTeleportable(rb.gameObject);
        if (!teleportable.CanUsePortal(this))
        {
            return;
        }

        Vector3 newPosition = TransformPosition(rb.position);
        Quaternion newRotation = TransformRotation(rb.rotation);

        rb.position = newPosition;
        rb.rotation = newRotation;
        rb.transform.SetPositionAndRotation(newPosition, newRotation);
        rb.linearVelocity = TransformDirection(rb.linearVelocity);
        rb.angularVelocity = TransformDirection(rb.angularVelocity);
        Physics.SyncTransforms();
        teleportable.BlockPortal(linkedPortal, cooldown);
    }

    private Vector3 TransformPosition(Vector3 worldPosition)
    {
        Vector3 localPosition = transform.InverseTransformPoint(worldPosition);
        localPosition = Quaternion.Euler(0f, 180f, 0f) * localPosition;
        return linkedPortal.transform.TransformPoint(localPosition) + linkedPortal.transform.forward * exitOffset;
    }

    private Quaternion TransformRotation(Quaternion worldRotation)
    {
        Quaternion localRotation = Quaternion.Inverse(transform.rotation) * worldRotation;
        return linkedPortal.transform.rotation * Quaternion.Euler(0f, 180f, 0f) * localRotation;
    }

    private Vector3 TransformDirection(Vector3 worldDirection)
    {
        Vector3 localDirection = transform.InverseTransformDirection(worldDirection);
        localDirection = Quaternion.Euler(0f, 180f, 0f) * localDirection;
        return linkedPortal.transform.TransformDirection(localDirection);
    }

    private Teleportable GetOrAddTeleportable(GameObject target)
    {
        Teleportable teleportable = target.GetComponent<Teleportable>();
        if (teleportable == null)
        {
            teleportable = target.AddComponent<Teleportable>();
        }

        return teleportable;
    }
}
