using UnityEngine;

public class SlidingDoor : MonoBehaviour
{
    [SerializeField] private Vector3 openOffset = new Vector3(0f, 3f, 0f);
    [SerializeField] private float moveSpeed = 4f;

    private Vector3 closedPosition;
    private bool isOpen;

    private void Awake()
    {
        closedPosition = transform.position;
    }

    private void Update()
    {
        Vector3 targetPosition = isOpen ? closedPosition + openOffset : closedPosition;
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
    }

    public void SetOpen(bool open)
    {
        isOpen = open;
    }
}
