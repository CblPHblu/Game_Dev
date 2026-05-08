using UnityEngine;

[RequireComponent(typeof(Collider))]
public class GoalTrigger : MonoBehaviour
{
    [SerializeField] private SlidingDoor linkedDoor;
    [SerializeField] private bool stayOpenAfterScore = true;
    [SerializeField] private Transform successVisual;
    [SerializeField] private Color inactiveColor = new Color(1f, 0.45f, 0.05f, 1f);
    [SerializeField] private Color activeColor = new Color(0.15f, 0.9f, 0.35f, 1f);

    private bool scored;
    private Collider goalArea;
    private Renderer successRenderer;

    public bool Scored => scored;

    private void Awake()
    {
        goalArea = GetComponent<Collider>();
        goalArea.isTrigger = true;

        if (successVisual != null)
        {
            successRenderer = successVisual.GetComponent<Renderer>();
            SetVisualColor(inactiveColor);
        }
    }

    private void Update()
    {
        if (!scored)
        {
            CheckForScore();
        }

        if (scored && stayOpenAfterScore && linkedDoor != null)
        {
            linkedDoor.SetOpen(true);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (scored)
        {
            return;
        }

        CarryableObject carryable = other.GetComponentInParent<CarryableObject>();
        if (carryable == null)
        {
            return;
        }

        scored = true;
        if (linkedDoor != null)
        {
            linkedDoor.SetOpen(true);
        }

        SetVisualColor(activeColor);
    }

    private void CheckForScore()
    {
        Bounds bounds = goalArea.bounds;
        Collider[] hits = Physics.OverlapBox(bounds.center, bounds.extents, transform.rotation, ~0, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < hits.Length; i++)
        {
            CarryableObject carryable = hits[i].GetComponentInParent<CarryableObject>();
            if (carryable != null)
            {
                scored = true;
                if (linkedDoor != null)
                {
                    linkedDoor.SetOpen(true);
                }

                SetVisualColor(activeColor);
                return;
            }
        }
    }

    private void SetVisualColor(Color color)
    {
        if (successRenderer != null)
        {
            successRenderer.material.color = color;
        }
    }
}
