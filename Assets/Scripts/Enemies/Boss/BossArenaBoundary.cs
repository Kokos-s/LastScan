using UnityEngine;

public class BossArenaBoundary : MonoBehaviour
{
    [SerializeField] private BossArenaController arenaController;

    private void OnTriggerEnter(Collider other)
    {
        if (arenaController == null)
        {
            Debug.LogError("BossArenaBoundary: Arena Controller is missing.");
            return;
        }

        arenaController.TryPreventExit(other);
    }
}
