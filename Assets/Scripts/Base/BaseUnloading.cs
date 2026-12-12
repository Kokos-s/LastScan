using UnityEngine;
public class BaseUnloading : MonoBehaviour
{
    [SerializeField] private float unloadInterval = 0.5f;
    private float unloadTimer;

    [SerializeField] private RoverHealth roverHealth;
    [SerializeField] private float repairPerOre = 2f;

    [SerializeField] private GameMissions missions;
    [SerializeField] private CaveMissionProgress caveMissionProgress;

    private RoverInventory inventory;
    private bool roverInZone;
    private RoverControls controls;

    public bool RoverInZone => roverInZone;

    public bool HasOre =>
        inventory != null && inventory.CollectedOre > 0;

    public bool HasDiamonds =>
        inventory != null && inventory.CollectedDiamonds > 0;

    public bool HasResources => HasOre || HasDiamonds;

    public bool OreMissionCompleted =>
        missions != null && missions.MissionCompleted;

    public bool IsUnloading =>
        roverInZone &&
        HasResources &&
        controls.Rover.Unload.IsPressed();
    private void Awake()
    {
        controls = new RoverControls();
    }
    private void OnEnable()
    {
        controls.Rover.Unload.Enable();
    }

    private void OnDisable()
    {
        controls.Rover.Unload.Disable();
    }

    private void FixedUpdate()
    {
        roverInZone = false;
    }

    private void LateUpdate()
    {
        if (!roverInZone ||
            !controls.Rover.Unload.IsPressed() ||
            !HasResources)
        {
            unloadTimer = unloadInterval;
            return;
        }

        unloadTimer -= Time.deltaTime;

        if (unloadTimer > 0)
            return;

        unloadTimer = unloadInterval;

        if (HasOre)
        {
            UnloadOre();
        }
        else if (HasDiamonds)
        {
            UnloadDiamonds();
        }
    }

    private void UnloadOre()
    {
        int amount = 1;

        inventory.RemoveOre(amount);

        if (missions != null)
            missions.AddDeliveryOre(amount);

        if (roverHealth != null)
            roverHealth.Repair(amount * repairPerOre);
    }

    private void UnloadDiamonds()
    {
        if (caveMissionProgress == null)
        {
            Debug.LogWarning(
                "BaseUnloading: CaveMissionProgress is not assigned."
            );
            return;
        }

        int amount = 1;

        int delivered = caveMissionProgress.DeliverMinerals(amount);

        if (delivered <= 0)
            return;

        inventory.RemoveDiamonds(delivered);
    }

    public void OnTriggerStay(Collider other)
    {
        RoverInventory foundInventory =
            other.GetComponentInParent<RoverInventory>();

        if (foundInventory != null)
        {
            inventory = foundInventory;
            roverInZone = true;
        }
    }
}

