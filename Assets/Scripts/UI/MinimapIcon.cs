using UnityEngine;

[DefaultExecutionOrder(100)]
public class MinimapIcon : MonoBehaviour
{
    [SerializeField] private Transform minimapCamera;

    private void LateUpdate()
    {
        if (RoverFullMap.ActiveMapCamera != null)
            transform.rotation = RoverFullMap.ActiveMapCamera.rotation;
        else
            transform.rotation = minimapCamera.rotation;
    }
}