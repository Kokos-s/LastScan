using UnityEngine;

public class FullMapPickup : MonoBehaviour
{
    [SerializeField] private AudioClip collectSound;
    private void OnTriggerEnter(Collider other)
    {
        RoverFullMap rover = other.GetComponentInParent<RoverFullMap>();

        if (rover != null && rover.TryAddCharge())
        {
            if (BatteryFeedback.Instance != null)
            {
                BatteryFeedback.Instance.PlayCollectEffect(
                    transform.position,
                    collectSound
                );
            }

            Destroy(gameObject);
        }
    }
}