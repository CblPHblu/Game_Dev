using UnityEngine;

public class Teleportable : MonoBehaviour
{
    private Portal blockedPortal;
    private float blockedUntil;

    public bool CanUsePortal(Portal portal)
    {
        return portal != blockedPortal || Time.time >= blockedUntil;
    }

    public void BlockPortal(Portal portal, float duration)
    {
        blockedPortal = portal;
        blockedUntil = Time.time + duration;
    }
}
