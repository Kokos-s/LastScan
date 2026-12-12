using TMPro;
using UnityEngine;
public class MissionDisplay : MonoBehaviour
{
    [SerializeField] private RoverInventory inventory;
    [SerializeField] private GameMissions missions;
    [SerializeField] private CaveMissionProgress caveMissionProgress;
    [SerializeField] private TextMeshProUGUI label;
    private void Update()
    {
        if (inventory == null || missions == null || label == null)
            return;

        if (!missions.CaveMissionStarted)
        {
            if (missions.MissionCompleted)
            {
                label.text = "Find the cave entrance";
                return;
            }

            label.text =
                "Ore on board: " + inventory.CollectedOre +
                "\nDelivered to Base: " +
                missions.DeliveredOre + " / " +
                missions.TargetOreAmount;

            return;
        }

        if (caveMissionProgress == null)
            return;

        string bossStatus = caveMissionProgress.BossDefeated
            ? "Lifeform: Defeated"
            : "Lifeform: Find and defeat";

        label.text =
            "Diamonds on board: " +
            inventory.CollectedDiamonds +

            "\nDelivered to Base: " +
            caveMissionProgress.DeliveredMinerals +
            " / " + caveMissionProgress.TargetMinerals +

            "\n" + bossStatus;
    }
}
