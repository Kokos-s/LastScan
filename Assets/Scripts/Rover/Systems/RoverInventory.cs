using UnityEngine;
public class RoverInventory : MonoBehaviour
{
    [SerializeField] private int collectedOre = 0;
    public int CollectedOre => collectedOre;
    public void AddOre()
    {
        collectedOre++;
    }
    public void AddOre(int amount)
    {
        collectedOre += amount;
    }
    public void RemoveOre(int amount)
    {
        collectedOre -= amount;
    }
    [SerializeField] private int collectedDiamonds = 0;
    public int CollectedDiamonds => collectedDiamonds;
    public void AddDiamond()
    {
        collectedDiamonds++;
    }
    public void AddDiamond(int amount)
    {
        collectedDiamonds += amount;
    }
    public void RemoveDiamonds(int amount)
    {
        collectedDiamonds -= amount;
    }
}
