using UnityEngine;
using UnityEngine.Events;

public class MineBlastTarget : MonoBehaviour
{
    [SerializeField] private UnityEvent<int> onBlast = new UnityEvent<int>();

    public void ApplyBlast(int damage)
    {
        onBlast.Invoke(damage);
    }
}
