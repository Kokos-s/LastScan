using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class RoverFullMap : MonoBehaviour
{
    [SerializeField] private Camera fullMapCamera;
    [SerializeField] private GameObject minimapUI;
    [SerializeField] private GameObject fullMapReadyLabel;
    [SerializeField] private float mapDuration = 4f;

    public static Transform ActiveMapCamera { get; private set; }

    private ScanTargets scanTargets;
    private ScanReveal[] mapTargets;
    private bool hasCharge;
    private bool isMapOpen;
    private bool minimapWasActive;

    private void Awake()
    {
        scanTargets = GetComponent<ScanTargets>();
        fullMapCamera.enabled = false;
        fullMapReadyLabel.SetActive(false);
    }

    private void Update()
    {
        if (!hasCharge || isMapOpen || Time.timeScale == 0f)
            return;

        if (Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
            StartCoroutine(ShowMap());
    }

    public bool TryAddCharge()
    {
        if (hasCharge)
            return false;

        hasCharge = true;
        fullMapReadyLabel.SetActive(true);
        return true;
    }

    private IEnumerator ShowMap()
    {
        hasCharge = false;
        isMapOpen = true;
        fullMapReadyLabel.SetActive(false);

        mapTargets = scanTargets.Targets;
        minimapWasActive = minimapUI.activeSelf;

        ActiveMapCamera = fullMapCamera.transform;
        minimapUI.SetActive(false);
        SetMarkersVisible(true);
        fullMapCamera.enabled = true;

        yield return new WaitForSeconds(mapDuration);

        CloseMap();
    }

    private void SetMarkersVisible(bool visible)
    {
        foreach (ScanReveal target in mapTargets)
        {
            if (target != null)
                target.SetFullMapOpen(visible);
        }
    }

    private void CloseMap()
    {
        isMapOpen = false;
        ActiveMapCamera = null;

        if (fullMapCamera != null)
            fullMapCamera.enabled = false;

        SetMarkersVisible(false);

        if (minimapUI != null)
            minimapUI.SetActive(minimapWasActive);
    }

    private void OnDisable()
    {
        if (isMapOpen)
        {
            StopAllCoroutines();
            CloseMap();
        }
    }
}