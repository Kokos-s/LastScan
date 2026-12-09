using UnityEngine;

public class RoverMinePlacer : MonoBehaviour
{
    [SerializeField] private RoverHealth roverHealth;
    [SerializeField] private RoverMine minePrefab;
    [SerializeField] private Transform dropPoint;
    [SerializeField] private int minesLeft = 3;
    [SerializeField] private bool requireCrystal = true;
    [SerializeField] private float placementRange = 3f;

    private RoverControls controls;

    private void Awake()
    {
        controls = new RoverControls();
    }

    private void OnEnable()
    {
        controls.Rover.Enable();
    }

    private void OnDisable()
    {
        controls.Rover.Disable();
    }

    private void OnDestroy()
    {
        controls.Dispose();
    }

    private void Update()
    {
        if (controls.Rover.PlaceMine.WasPressedThisFrame())
            TryPlaceMine();
    }

    private void TryPlaceMine()
    {
        if (Time.timeScale == 0f || roverHealth.IsDead || minesLeft <= 0)
            return;

        if (requireCrystal)
        {
            CrystalMineSpot crystal = FindNearestCrystal();
            if (crystal == null)
                return;

            crystal.PlaceMine(minePrefab);
        }
        else
        {
            Instantiate(minePrefab, dropPoint.position, Quaternion.identity);
        }

        minesLeft--;
    }

    private CrystalMineSpot FindNearestCrystal()
    {
        CrystalMineSpot nearest = null;
        float nearestDistance = placementRange;
        Vector3 origin = dropPoint.position;
        Collider[] hits = Physics.OverlapSphere(origin, placementRange, Physics.AllLayers, QueryTriggerInteraction.Collide);

        foreach (Collider hit in hits)
        {
            CrystalMineSpot spot = hit.GetComponentInParent<CrystalMineSpot>();
            if (spot == null || spot.HasMine())
                continue;

            float distance = Vector3.Distance(origin, spot.GetMinePosition());
            if (distance <= nearestDistance)
            {
                nearest = spot;
                nearestDistance = distance;
            }
        }

        return nearest;
    }
}
