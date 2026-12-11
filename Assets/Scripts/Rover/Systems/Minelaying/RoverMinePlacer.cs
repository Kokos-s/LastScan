using UnityEngine;

public class RoverMinePlacer : MonoBehaviour
{
    [SerializeField] private RoverHealth roverHealth;
    [SerializeField] private RoverMine minePrefab;
    [SerializeField] private Transform dropPoint;
    [SerializeField] private int minesLeft = 3;
    [SerializeField] private bool requireCrystal = true;
    [SerializeField] private float placementRange = 3f;
    [SerializeField] private GameObject blastMiningHint;

    private RoverControls controls;
    private bool firstMinePlaced;

    private void Awake()
    {
        controls = new RoverControls();
        SetHintVisible(false);
    }

    private void OnEnable()
    {
        controls.Rover.Enable();
    }

    private void OnDisable()
    {
        controls.Rover.Disable();
        SetHintVisible(false);
    }

    private void OnDestroy()
    {
        controls.Dispose();
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
            return;

        if (roverHealth.IsDead || minesLeft <= 0)
        {
            SetHintVisible(false);
            return;
        }

        bool mineButtonPressed = controls.Rover.PlaceMine.WasPressedThisFrame();

        if (firstMinePlaced && !mineButtonPressed)
            return;

        CrystalMineSpot crystal = FindNearestCrystal();

        if (!firstMinePlaced)
            SetHintVisible(crystal != null);

        if (mineButtonPressed)
            TryPlaceMine(crystal);
    }

    private void SetHintVisible(bool visible)
    {
        if (blastMiningHint != null && blastMiningHint.activeSelf != visible)
            blastMiningHint.SetActive(visible);
    }

    private void TryPlaceMine(CrystalMineSpot crystal)
    {
        if (requireCrystal)
        {
            if (crystal == null)
                return;

            crystal.PlaceMine(minePrefab);
        }
        else
        {
            Instantiate(minePrefab, dropPoint.position, Quaternion.identity);
        }

        minesLeft--;
        firstMinePlaced = true;
        SetHintVisible(false);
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