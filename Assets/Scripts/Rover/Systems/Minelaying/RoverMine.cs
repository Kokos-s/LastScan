using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoverMine : MonoBehaviour
{
    [SerializeField] private float fuseSeconds = 20f;
    [SerializeField] private float blastRadius = 3f;
    [SerializeField] private int damage = 1;
    [SerializeField] private GameObject explosionEffect;

    private IEnumerator Start()
    {
        yield return new WaitForSeconds(fuseSeconds);
        Explode();
    }

    private void Explode()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, blastRadius, Physics.AllLayers, QueryTriggerInteraction.Collide);
        List<MineBlastTarget> hitTargets = new List<MineBlastTarget>();

        foreach (Collider hit in hits)
        {
            if (hit == null)
                continue;

            MineBlastTarget target = hit.GetComponentInParent<MineBlastTarget>();

            if (target != null && !hitTargets.Contains(target))
            {
                hitTargets.Add(target);
                target.ApplyBlast(damage);
            }
        }

        if (explosionEffect != null)
            Instantiate(explosionEffect, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, blastRadius);
    }
}
