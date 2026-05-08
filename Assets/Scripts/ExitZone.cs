using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ExitZone : MonoBehaviour
{
    [SerializeField] private LevelGoal levelGoal;

    private Collider zoneCollider;

    private void Awake()
    {
        zoneCollider = GetComponent<Collider>();
        zoneCollider.isTrigger = true;

        if (levelGoal == null)
        {
            levelGoal = FindFirstObjectByType<LevelGoal>();
        }
    }

    private void Update()
    {
        if (levelGoal == null || levelGoal.IsCompleted)
        {
            return;
        }

        Bounds bounds = zoneCollider.bounds;
        Collider[] hits = Physics.OverlapBox(bounds.center, bounds.extents, transform.rotation, ~0, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i].GetComponentInParent<CharacterController>() != null)
            {
                levelGoal.CompleteLevel();
                return;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (levelGoal == null || other.GetComponentInParent<CharacterController>() == null)
        {
            return;
        }

        levelGoal.CompleteLevel();
    }
}
