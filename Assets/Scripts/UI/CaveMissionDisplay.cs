using UnityEngine;
using TMPro;

public class CaveMissionDisplay : MonoBehaviour
{
    [SerializeField] private CaveMissionProgress missionProgress;
    [SerializeField] private TextMeshProUGUI label;

    private void Update()
    {
        if (missionProgress == null || label == null)
            return;

        string bossStatus = missionProgress.BossDefeated
            ? "Lifeform: Defeated"
            : "Lifeform: Find and defeat";

        label.text =
            "Minerals on board: " +
            missionProgress.MineralsOnBoard + " / " +
            missionProgress.TargetMinerals +

            "\nDelivered to base: " +
            missionProgress.DeliveredMinerals + " / " +
            missionProgress.TargetMinerals +

            "\n" + bossStatus;
    }
}
