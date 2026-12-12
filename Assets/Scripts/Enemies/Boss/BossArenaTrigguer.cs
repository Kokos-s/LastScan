using UnityEngine;

public class BossArenaTrigguer : MonoBehaviour
{
    [SerializeField] private BossArenaController arenaController;

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<RoverHealth>() == null)
            return;

        if (arenaController == null)
        {
            Debug.LogError("BossArenaTrigguer: Arena Controller is missing.");
            return;
        }

        arenaController.EnterArena();
    }
}
