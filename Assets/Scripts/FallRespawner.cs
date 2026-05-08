using UnityEngine;

public class FallRespawner : MonoBehaviour
{
    [SerializeField] private Transform respawnPoint;
    [SerializeField] private float fallY = -8f;
    [SerializeField] private bool useStartAsRespawnPoint = true;

    private CharacterController characterController;
    private Rigidbody rb;
    private Vector3 startPosition;
    private Quaternion startRotation;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        rb = GetComponent<Rigidbody>();
        startPosition = transform.position;
        startRotation = transform.rotation;
    }

    private void Update()
    {
        if (transform.position.y < fallY)
        {
            Respawn();
        }
    }

    public void Respawn()
    {
        Vector3 targetPosition = respawnPoint != null ? respawnPoint.position : startPosition;
        Quaternion targetRotation = respawnPoint != null ? respawnPoint.rotation : startRotation;

        if (characterController != null)
        {
            characterController.enabled = false;
            transform.SetPositionAndRotation(targetPosition, targetRotation);
            characterController.enabled = true;

            FirstPersonController fps = GetComponent<FirstPersonController>();
            if (fps != null)
            {
                fps.TeleportTo(targetPosition, targetRotation, Vector3.zero);
            }

            return;
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.position = targetPosition;
            rb.rotation = targetRotation;
            transform.SetPositionAndRotation(targetPosition, targetRotation);
            Physics.SyncTransforms();
            return;
        }

        transform.SetPositionAndRotation(targetPosition, targetRotation);
    }
}
