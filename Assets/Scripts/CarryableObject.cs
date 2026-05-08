using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CarryableObject : MonoBehaviour
{
    [SerializeField] private float heldDrag = 12f;
    [SerializeField] private float heldAngularDrag = 12f;

    private Rigidbody rb;
    private float originalDrag;
    private float originalAngularDrag;
    private CollisionDetectionMode originalCollisionMode;
    private RigidbodyInterpolation originalInterpolation;

    public Rigidbody Rigidbody => rb;
    public bool IsHeld { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void PickUp()
    {
        IsHeld = true;
        originalDrag = rb.linearDamping;
        originalAngularDrag = rb.angularDamping;
        originalCollisionMode = rb.collisionDetectionMode;
        originalInterpolation = rb.interpolation;

        rb.linearDamping = heldDrag;
        rb.angularDamping = heldAngularDrag;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    public void Drop()
    {
        IsHeld = false;
        rb.linearDamping = originalDrag;
        rb.angularDamping = originalAngularDrag;
        rb.collisionDetectionMode = originalCollisionMode;
        rb.interpolation = originalInterpolation;
    }
}
