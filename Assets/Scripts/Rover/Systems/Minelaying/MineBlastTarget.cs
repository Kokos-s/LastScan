
using UnityEngine;
using UnityEngine.Events;
public class MineBlastTarget : MonoBehaviour
{
    [SerializeField]
    private UnityEvent<int> onBlast = new UnityEvent<int>();

    [SerializeField] private GameObject mineralPrefab;
    [SerializeField] private Transform spawnPoint;

    private bool mineralSpawned;

    public void ApplyBlast(int damage)
    {
        onBlast.Invoke(damage);

        if (mineralSpawned || mineralPrefab == null)
            return;

        Vector3 spawnPosition = spawnPoint != null? spawnPoint.position: transform.position;

        Instantiate(mineralPrefab,spawnPosition,Quaternion.identity);

        mineralSpawned = true;
    }
}
