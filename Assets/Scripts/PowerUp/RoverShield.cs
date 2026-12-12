using System.Collections;
using UnityEngine;

public class RoverShield : MonoBehaviour
{
    [SerializeField] private float shieldDuration = 10f;
    [SerializeField] private float blockingRadius = 5f;

    [SerializeField] private GameObject shieldVisual;
    [SerializeField] private float expandDuration = 0.5f;
    [SerializeField] private float disappearDuration = 0.3f;

    private Vector3 originalScale;
    private Coroutine shieldCoroutine;

    public bool IsActive { get; private set; }

    public float BlockingRadius => blockingRadius;

    private void Awake()
    {
        if (shieldVisual != null)
        {
            originalScale = shieldVisual.transform.localScale;
            shieldVisual.SetActive(false);
        }
    }
    public void ActivateShield()
    {
        if (shieldCoroutine != null)
            StopCoroutine(shieldCoroutine);

        shieldCoroutine = StartCoroutine(ShieldRoutine());
    }
    private IEnumerator ShieldRoutine()
    {
        IsActive = true;

        if (shieldVisual != null)
        {
            shieldVisual.SetActive(true);
            shieldVisual.transform.localScale = Vector3.zero;

            float timer = 0f;

            while (timer < expandDuration)
            {
                timer += Time.deltaTime;

                float progress = Mathf.Clamp01(timer / expandDuration);

                shieldVisual.transform.localScale =
                    Vector3.Lerp(Vector3.zero, originalScale, progress);

                yield return null;
            }

            shieldVisual.transform.localScale = originalScale;
        }

        yield return new WaitForSeconds(shieldDuration);

        IsActive = false;

        if (shieldVisual != null)
        {
            float timer = 0f;

            while (timer < disappearDuration)
            {
                timer += Time.deltaTime;

                float progress = Mathf.Clamp01(timer / disappearDuration);

                shieldVisual.transform.localScale =
                    Vector3.Lerp(originalScale, Vector3.zero, progress);

                yield return null;
            }

            shieldVisual.SetActive(false);
            shieldVisual.transform.localScale = originalScale;
        }

        shieldCoroutine = null;
    }
}