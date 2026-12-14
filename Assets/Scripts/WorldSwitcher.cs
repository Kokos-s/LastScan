using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using USceneManager = UnityEngine.SceneManagement.SceneManager;

public class WorldSwitcher : MonoBehaviour
{
    [SerializeField] private GameObject surfaceWorld;
    [SerializeField] private Transform returnPoint;

    [SerializeField] private string caveSceneName = "Boss_Cave";
    [SerializeField] private string caveRootName = "CaveWorld";
    [SerializeField] private string caveSpawnName = "CaveSpawnPoint";
    [SerializeField] private CaveIntroPanel caveIntroPanel;

    [SerializeField] private GameMissions gameMissions;
    [SerializeField] private GameObject surfaceMissionPanel;
    [SerializeField] private GameObject caveMissionPanel;

    [SerializeField] private CanvasGroup fadeGroup;
    [SerializeField] private float fadeTime = 0.4f;

    private GameObject caveWorld;
    private Transform caveSpawn;
    private bool busy = false;
    private bool inCave = false;

    public bool InCave => inCave;

    public Transform CaveSpawn => caveSpawn;

    public Transform CurrentWorldRoot
    {
        get
        {
            if (inCave && caveWorld != null)
                return caveWorld.transform;

            return surfaceWorld != null
                ? surfaceWorld.transform
                : null;
        }
    }

    private void Start()
    {
        UpdateMissionPanels();
    }

    [ContextMenu("Test Enter Cave")]
    public void EnterCave()
    {
        if (busy || inCave)
            return;

        StartCoroutine(EnterRoutine());
    }

    [ContextMenu("Test Exit Cave")]
    public void ExitCave()
    {
        if (busy || !inCave)
            return;

        StartCoroutine(ExitRoutine());
    }

    private IEnumerator EnterRoutine()
    {
        busy = true;

        yield return Fade(1f);

        Scene caveScene =
            USceneManager.GetSceneByName(caveSceneName);

        if (!caveScene.isLoaded)
        {
            AsyncOperation op =
                USceneManager.LoadSceneAsync(
                    caveSceneName,
                    LoadSceneMode.Additive
                );

            while (!op.isDone)
                yield return null;

            caveScene = USceneManager.GetSceneByName(caveSceneName);
        }

        if (caveWorld == null)
            FindCaveObjects(caveScene);

        if (caveWorld == null || caveSpawn == null)
        {
            Debug.LogError(
                "WorldSwitcher: CaveWorld or CaveSpawnPoint not found."
            );

            busy = false;
            yield return Fade(0f);
            yield break;
        }

        caveWorld.SetActive(true);
        surfaceWorld.SetActive(false);

        USceneManager.SetActiveScene(caveScene);

        TeleportRover(caveSpawn);

        inCave = true;

        if (gameMissions != null)
            gameMissions.StartCaveMission();

        UpdateMissionPanels();

        yield return Fade(0f);
        yield return new WaitForSeconds(2f);

        if (caveIntroPanel != null)
            caveIntroPanel.ShowIntro(caveMissionPanel);

        busy = false;
    }

    private IEnumerator ExitRoutine()
    {
        busy = true;

        yield return Fade(1f);

        surfaceWorld.SetActive(true);
        caveWorld.SetActive(false);

        USceneManager.SetActiveScene(gameObject.scene);

        TeleportRover(returnPoint);

        inCave = false;

        UpdateMissionPanels();

        yield return Fade(0f);

        busy = false;
    }

    private void UpdateMissionPanels()
    {
        if (surfaceMissionPanel != null)
            surfaceMissionPanel.SetActive(!inCave);

        if (caveMissionPanel != null)
            caveMissionPanel.SetActive(inCave);
    }

    private void FindCaveObjects(Scene caveScene)
    {
        foreach (GameObject root in caveScene.GetRootGameObjects())
        {
            if (root.name == caveRootName)
            {
                caveWorld = root;

                Transform spawn =
                    root.transform.Find(caveSpawnName);

                if (spawn != null)
                    caveSpawn = spawn;

                break;
            }
        }
    }

    private void TeleportRover(Transform point)
    {
        GameObject rover =
            GameObject.FindGameObjectWithTag("Player");

        if (rover == null)
        {
            Debug.LogError(
                "WorldSwitcher: Player not found."
            );
            return;
        }

        CharacterController cc =
            rover.GetComponent<CharacterController>();

        if (cc != null)
            cc.enabled = false;

        Rigidbody rb = rover.GetComponent<Rigidbody>();

        if (rb == null)
            rb = rover.GetComponentInParent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        rover.transform.SetPositionAndRotation(
            point.position,
            point.rotation
        );

        Physics.SyncTransforms();

        if (cc != null)
            cc.enabled = true;
    }

    private IEnumerator Fade(float target)
    {
        if (fadeGroup == null)
            yield break;

        float start = fadeGroup.alpha;
        float t = 0f;

        while (t < fadeTime)
        {
            t += Time.unscaledDeltaTime;

            fadeGroup.alpha = Mathf.Lerp(
                start,
                target,
                t / fadeTime
            );

            yield return null;
        }

        fadeGroup.alpha = target;
    }
}
