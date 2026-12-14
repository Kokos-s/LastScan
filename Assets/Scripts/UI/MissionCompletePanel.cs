using System.Collections;
using UnityEngine;
using TMPro;
public class MissionCompletePanel : MonoBehaviour
{
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private GameObject missionPanel;
    [SerializeField] private string message = "Mission finished!";
    [SerializeField] private float autoHideDelay = 6f;
    private void Awake()
    {
        if (panelRoot != null)
            panelRoot.SetActive(false);
    }
    public void Show()
    {
        PlayerActionLock.SetLock(PlayerActionLock.LockReason.MissionComplete, true);
        if (missionPanel != null)
            missionPanel.SetActive(false);

        if (panelRoot != null)
            panelRoot.SetActive(true);

        if (messageText != null)
            messageText.text = message;

        if (autoHideDelay > 0f)
        {
            StopAllCoroutines();
            StartCoroutine(HideAfterDelay());
        }
    }
    public void Hide()
    {
        PlayerActionLock.SetLock(PlayerActionLock.LockReason.MissionComplete, false);
        if (panelRoot != null)
            panelRoot.SetActive(false);

        if (missionPanel != null)
            missionPanel.SetActive(true);
    }
    private IEnumerator HideAfterDelay()
    {
        yield return new WaitForSeconds(autoHideDelay);
        Hide();
    }

    private void OnDisable()
    {
        PlayerActionLock.SetLock(PlayerActionLock.LockReason.MissionComplete, false);
    }
}
