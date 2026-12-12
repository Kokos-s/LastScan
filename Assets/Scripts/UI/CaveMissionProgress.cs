using UnityEngine;

public class CaveMissionProgress : MonoBehaviour
{
    [SerializeField] private int targetMinerals = 3;

    public int MineralsOnBoard { get; private set; }
    public int DeliveredMinerals { get; private set; }

    public bool BossDefeated { get; private set; }

    public int TargetMinerals => targetMinerals;

    public void AddMineral(int amount = 1)
    {
        int remaining = targetMinerals -
            MineralsOnBoard - DeliveredMinerals;

        if (remaining <= 0 || amount <= 0)
            return;

        MineralsOnBoard += Mathf.Min(amount, remaining);
    }

    public int DeliverMinerals(int amount)
    {
        int delivered = Mathf.Min(
            Mathf.Max(0, amount),
            MineralsOnBoard
        );

        MineralsOnBoard -= delivered;
        DeliveredMinerals += delivered;

        return delivered;
    }

    public void MarkBossDefeated()
    {
        BossDefeated = true;
    }
}
