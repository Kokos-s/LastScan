using System;
using UnityEngine;
public class GameMissions : MonoBehaviour
{
    [SerializeField] private int targetOreAmount = 2;
    private int deliveredOre = 0;
    private bool missionCompleted = false;
    private bool caveMissionStarted = false;
    public int TargetOreAmount => targetOreAmount;
    public int DeliveredOre => deliveredOre;
    public bool MissionCompleted => missionCompleted;
    public bool CaveMissionStarted => caveMissionStarted;
    public event Action OnMissionCompleted;

    public void AddDeliveryOre(int amount)
    {
        if (missionCompleted) 
            return;
        deliveredOre += amount;
        if (deliveredOre >= targetOreAmount)
        {
            deliveredOre = targetOreAmount;
            missionCompleted = true;
            OnMissionCompleted?.Invoke();
        }
    }

    public void StartCaveMission()
    {
        if (!missionCompleted) 
            return;
        caveMissionStarted = true;
    }
}
