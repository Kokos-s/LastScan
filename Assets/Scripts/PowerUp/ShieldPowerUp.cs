using UnityEngine;

public class ShieldPowerUp : MonoBehaviour
{
    [SerializeField] private AudioClip collectSound;

    private void OnTriggerEnter(Collider other)
    {
        RoverShield roverShield =
            other.GetComponentInParent<RoverShield>();

        if (roverShield == null)
            return;

        roverShield.ActivateShield();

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
