using UnityEngine;
using TMPro;
public class BaseUnloadingDisplay : MonoBehaviour
{
    [SerializeField] private BaseUnloading unloading;
    [SerializeField] private TextMeshProUGUI label;

    private void Update()
    {
        if (!unloading.RoverInZone)
        {
            label.enabled = false;
            return;
        }

        if (unloading.HasOre)
        {
            label.enabled = true;

            if (unloading.IsUnloading)
            {
                label.text =
                    "Unloading ore... Repairing rover...";
            }
            else
            {
                label.text =
                    "Hold F to unload ore and repair your rover.";
            }

            return;
        }

        if (unloading.HasDiamonds)
        {
            label.enabled = true;

            if (unloading.IsUnloading)
            {
                label.text = "Unloading diamonds...";
            }
            else
            {
                label.text = "Hold F to unload diamonds.";
            }

            return;
        }

        if (unloading.OreMissionCompleted)
        {
            label.enabled = false;
            return;
        }
        label.enabled = true;
        label.text = "No ore on board.";
    }
}
