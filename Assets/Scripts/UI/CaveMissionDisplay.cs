using UnityEngine;
using TMPro;
public class CaveMissionDisplay : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RoverInventory inventory;
    [SerializeField] private CaveMissionProgress missionProgress;
    [SerializeField] private TextMeshProUGUI label;

    private void Update()
    {
        if (inventory == null || missionProgress == null || label == null)
            return;

        string bossStatus = missionProgress.BossDefeated
            ? "Lifeform: Defeated"
            : "Lifeform: Find and defeat";

        label.text =
            "Diamonds on board: " +
            inventory.CollectedDiamonds +

            "\nDelivered to Base: " +
            missionProgress.DeliveredMinerals +
            " / " + missionProgress.TargetMinerals +

            "\n" + bossStatus;
    }
}

