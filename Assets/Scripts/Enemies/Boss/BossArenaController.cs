using UnityEngine;

public class BossArenaController : MonoBehaviour
{
    [SerializeField] private Health bossHealth;
    [SerializeField] private GameObject bossHealthBar;

    [SerializeField] private Collider exitBoundary;
    [SerializeField] private Transform returnPoint;
    [SerializeField] private Transform arenaRespawnPoint;

    private bool arenaEntered;
    private bool bossDefeated;

    public bool IsArenaLocked => arenaEntered && !bossDefeated;
    public Transform ArenaRespawnPoint => arenaRespawnPoint;

    private void Awake()
    {
        if (exitBoundary != null)
            exitBoundary.enabled = false;

        if (bossHealthBar != null)
            bossHealthBar.SetActive(false);
    }

    private void OnEnable()
    {
        if (bossHealth != null)
            bossHealth.onDeath.AddListener(OnBossDefeated);
    }

    private void OnDisable()
    {
        if (bossHealth != null)
            bossHealth.onDeath.RemoveListener(OnBossDefeated);
    }

    public void EnterArena()
    {
        if (arenaEntered || bossDefeated)
            return;

        arenaEntered = true;

        if (exitBoundary != null)
            exitBoundary.enabled = true;

        if (bossHealthBar != null)
            bossHealthBar.SetActive(true);

        Debug.Log("Boss Arena: entered. Exit locked.");
    }

    public void TryPreventExit(Collider other)
    {
        if (!IsArenaLocked)
            return;

        RoverHealth rover = other.GetComponentInParent<RoverHealth>();

        if (rover == null || returnPoint == null)
            return;

        Rigidbody rb = rover.GetComponentInParent<Rigidbody>();

        if (rb != null)
        {
            rb.position = returnPoint.position;
            rb.rotation = returnPoint.rotation;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        else
        {
            rover.transform.SetPositionAndRotation(
                returnPoint.position,
                returnPoint.rotation
            );
        }

        Physics.SyncTransforms();
    }

    private void OnBossDefeated()
    {
        if (bossDefeated)
            return;

        bossDefeated = true;

        if (exitBoundary != null)
            exitBoundary.enabled = false;

        if (bossHealthBar != null)
            bossHealthBar.SetActive(false);

        Debug.Log("Boss Arena: boss defeated. Exit unlocked.");
    }
}
