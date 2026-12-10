using UnityEngine;

public class FullMapPickup : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        RoverFullMap rover = other.GetComponentInParent<RoverFullMap>();

        if (rover != null && rover.TryAddCharge())
            Destroy(gameObject);
    }
}