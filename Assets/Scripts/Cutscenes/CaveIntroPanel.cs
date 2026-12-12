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

    private void Awake()
    {
        if (panelRoot != null)
            panelRoot.SetActive(false);
    }

    public void ShowIntro()
    {
        if (hasPlayed)
            return;

        hasPlayed = true;
        StartCoroutine(ShowRoutine());
    }

    private IEnumerator ShowRoutine()
    {
        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        if (messageText != null)
            messageText.text = message;

        if (panelRoot != null)
            panelRoot.SetActive(true);

        yield return new WaitForSecondsRealtime(displayDuration);

        if (panelRoot != null)
            panelRoot.SetActive(false);

        Time.timeScale = previousTimeScale;
    }
}
