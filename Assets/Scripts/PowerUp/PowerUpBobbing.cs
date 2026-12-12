using UnityEngine;

public class PowerUpBobbing : MonoBehaviour
{
    [SerializeField] private float bobHeight = 0.4f;
    [SerializeField] private float bobSpeed = 3f;

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.localPosition;
    }

    private void Update()
    {
        float verticalOffset = Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.localPosition = startPosition + Vector3.up * verticalOffset;
    }
}