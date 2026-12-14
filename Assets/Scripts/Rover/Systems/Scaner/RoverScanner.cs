using UnityEngine;
public class RoverScanner : MonoBehaviour
{
    [SerializeField] private RoverEnergy energy;
    [SerializeField] private RoverHealth roverHealth;
    [SerializeField] private float scanEnergyCost = 10f;
    [SerializeField] private AnomalyMovement[] anomalies;
    [SerializeField] private GameObject scanPulsePrefab;
    [SerializeField] private GameObject scanActiveLabel;
    [SerializeField] private GameObject notEnoughEnergyLabel;
    [SerializeField] private float notEnoughEnergyLabelDuration = 2f;

    private RoverControls controls;
    private float scanLabelTimer = 0f;
    private float notEnoughEnergyTimer = 0f;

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

    private void Update()
    {
        if (PlayerActionLock.IsLocked || Time.timeScale == 0f)
        {
            scanLabelTimer = 0f;
            notEnoughEnergyTimer = 0f;

            if (scanActiveLabel != null)
                scanActiveLabel.SetActive(false);

            if (notEnoughEnergyLabel != null)
                notEnoughEnergyLabel.SetActive(false);

            return;
        }

        if (controls.Rover.Scan.WasPressedThisFrame() && scanLabelTimer <= 0f)
            TryActivateScan();

        if (scanLabelTimer > 0f)
        {
            scanLabelTimer -= Time.deltaTime;

            if (scanLabelTimer <= 0f && scanActiveLabel != null)
                scanActiveLabel.SetActive(false);
        }

        if (notEnoughEnergyTimer > 0f)
        {
            notEnoughEnergyTimer -= Time.deltaTime;

            if (notEnoughEnergyTimer <= 0f && notEnoughEnergyLabel != null)
                notEnoughEnergyLabel.SetActive(false);
        }
    }

    private void TryActivateScan()
    {
        if (roverHealth.IsDead)
            return;

        if (energy.TryConsume(scanEnergyCost))
        {
            GameObject pulseObject = Instantiate(scanPulsePrefab, transform.position, Quaternion.identity);

            ScanRevealDetector detector = pulseObject.GetComponent<ScanRevealDetector>();

            if (detector != null)
                detector.SetTargets(GetComponent<ScanTargets>().Targets);

            ScanPulseEffect pulseEffect = pulseObject.GetComponent<ScanPulseEffect>();

            if (scanActiveLabel != null)
                scanActiveLabel.SetActive(true);

            scanLabelTimer = pulseEffect.Duration;

            foreach (AnomalyMovement anomaly in anomalies)
                if (anomaly != null)
                    anomaly.OnScanUsed(transform.position);
        }
        else
        {
            if (notEnoughEnergyLabel != null)
                notEnoughEnergyLabel.SetActive(true);

            notEnoughEnergyTimer = notEnoughEnergyLabelDuration;
        }
    }
}