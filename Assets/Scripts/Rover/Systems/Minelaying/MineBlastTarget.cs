using UnityEngine;
using UnityEngine.Events;
public class MineBlastTarget : MonoBehaviour
{
    [SerializeField]
    private UnityEvent<int> onBlast = new UnityEvent<int>();

    private bool diamondCollected;

    public void ApplyBlast(int damage, RoverInventory inventory)
    {
        onBlast.Invoke(damage);

        if (diamondCollected)
            return;

        if (inventory == null)
        {
            Debug.LogWarning("RoverInventory not found. Diamond could not be collected.");
            return;
        }

        inventory.AddDiamond();
        diamondCollected = true;

        Debug.Log("Diamond collected! Total: " + inventory.CollectedDiamonds);
    }
}