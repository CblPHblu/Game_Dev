using UnityEngine;

[RequireComponent(typeof(Collider))]
public class PortalBlocker : MonoBehaviour
{
    private void Awake()
    {
        Collider blocker = GetComponent<Collider>();
        blocker.isTrigger = true;
    }
}
