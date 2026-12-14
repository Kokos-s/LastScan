using System.Collections;
using UnityEngine;
using TMPro;
public class CaveIntroPanel : MonoBehaviour
{
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private float displayDuration = 8f;

    [TextArea(4, 8)]
    [SerializeField]
    private string message =
        "SUBSURFACE MINING\n\n" +
        "Underground minerals are harder than surface deposits. " +
        "Use mines to break the crystals and collect their mineral samples.\n\n" +
        "UNKNOWN LIFEFORM DETECTED\n\n" +
        "A lifeform has been detected deep within the cave. " +
        "Find it and defeat it.";

    private bool hasPlayed;
    private float previousTimeScale;
    private GameObject missionPanelToHide;
    private bool missionPanelWasActive;
    private bool introInProgress;

    private void Awake()
    {
        if (panelRoot != null)
            panelRoot.SetActive(false);
    }

    public void ShowIntro(GameObject missionPanel = null)
    {
        if (hasPlayed)
            return;

        hasPlayed = true;
        missionPanelToHide = missionPanel;
        StartCoroutine(ShowRoutine());
    }

    private IEnumerator ShowRoutine()
    {
        previousTimeScale = Time.timeScale;
        introInProgress = true;
        Time.timeScale = 0f;
        PlayerActionLock.SetLock(PlayerActionLock.LockReason.CaveIntro, true);

        if (missionPanelToHide != null)
        {
            missionPanelWasActive = missionPanelToHide.activeSelf;
            missionPanelToHide.SetActive(false);
        }

        if (messageText != null)
            messageText.text = message;

        if (panelRoot != null)
            panelRoot.SetActive(true);

        yield return new WaitForSecondsRealtime(displayDuration);

        if (panelRoot != null)
            panelRoot.SetActive(false);

        if (missionPanelToHide != null)
            missionPanelToHide.SetActive(missionPanelWasActive);

        Time.timeScale = previousTimeScale;
        PlayerActionLock.SetLock(PlayerActionLock.LockReason.CaveIntro, false);
        introInProgress = false;
    }
    private void OnDestroy()
    {
        PlayerActionLock.SetLock(
            PlayerActionLock.LockReason.CaveIntro,
            false
        );

        if (introInProgress)
        {
            Time.timeScale = previousTimeScale;
        }
    }
}
