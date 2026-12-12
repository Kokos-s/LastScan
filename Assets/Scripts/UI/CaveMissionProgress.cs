using System;
using UnityEngine;
public class CaveMissionProgress : MonoBehaviour
{
    [SerializeField] private int targetMinerals = 3;

    public int DeliveredMinerals { get; private set; }
    public bool BossDefeated { get; private set; }
    public int TargetMinerals => targetMinerals;

    public event Action OnProgressChanged;

    public int DeliverMinerals(int amount)
    {
        int remaining = targetMinerals - DeliveredMinerals;

        int delivered = Mathf.Min(
            Mathf.Max(0, amount),
            remaining
        );

        DeliveredMinerals += delivered;

        if (delivered > 0)
            OnProgressChanged?.Invoke();

        return delivered;
    }
    public void MarkBossDefeated()
    {
        if (BossDefeated) return;

        BossDefeated = true;
        OnProgressChanged?.Invoke();
    }
}


