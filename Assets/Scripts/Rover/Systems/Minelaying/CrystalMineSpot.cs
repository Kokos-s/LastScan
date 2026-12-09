using UnityEngine;

public class CrystalMineSpot : MonoBehaviour
{
    [SerializeField] private Transform minePoint;
    private RoverMine placedMine;

    public bool HasMine()
    {
        return placedMine != null;
    }

    public Vector3 GetMinePosition()
    {
        if (minePoint != null)
            return minePoint.position;

        return transform.position;
    }

    public void PlaceMine(RoverMine minePrefab)
    {
        placedMine = Instantiate(minePrefab, GetMinePosition(), Quaternion.identity);
    }
}