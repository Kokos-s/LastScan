using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoverMine : MonoBehaviour
{
    [SerializeField] private float fuseSeconds = 5f;
    [SerializeField] private float blastRadius = 3f;
    [SerializeField] private int damage = 3;   
    [SerializeField] private GameObject explosionEffect;
    [SerializeField] private AudioClip tickSound;
    [SerializeField] private AudioClip explosionSound;
    [SerializeField] private GameObject armedLight;

    private IEnumerator Start()
    {
        StartCoroutine(BlinkAndTick());

        yield return new WaitForSeconds(fuseSeconds);
        Explode();
    }

    private IEnumerator BlinkAndTick()
    {
        AudioSource speaker = gameObject.AddComponent<AudioSource>();
        float explosionTime = Time.time + fuseSeconds;

        while (Time.time < explosionTime)
        {
            if (armedLight != null)
                armedLight.SetActive(true);

            if (tickSound != null)
                speaker.PlayOneShot(tickSound, 0.5f);

            yield return new WaitForSeconds(0.14f);

            if (armedLight != null)
                armedLight.SetActive(false);

            if (explosionTime - Time.time <= 3f)
                yield return new WaitForSeconds(0.11f);
            else
                yield return new WaitForSeconds(0.86f);
        }
    }

    private void Explode()
    {
        Collider[] hits = Physics.OverlapSphere(
            transform.position,
            blastRadius,
            Physics.AllLayers,
            QueryTriggerInteraction.Collide
        );

        RoverInventory inventory = FindFirstObjectByType<RoverInventory>();

        HashSet<object> done = new HashSet<object>();

        foreach (Collider hit in hits)
        {
            if (hit == null)
                continue;

           
            RoverHealth rover = hit.GetComponentInParent<RoverHealth>();
            if (rover != null && !rover.IsDead && done.Add(rover))
                rover.TakeImpactDamage(damage);

           
            MineBlastTarget target = hit.GetComponentInParent<MineBlastTarget>();
            if (target != null && done.Add(target))
                target.ApplyBlast(damage, inventory);

            
            bool isBoss = hit.GetComponentInParent<BossController>() != null;
            bool isKamikaze = hit.GetComponentInParent<KamikazeEnemy>() != null;

            if (isBoss || isKamikaze)
            {
                IDamageable enemy = hit.GetComponentInParent<IDamageable>();
                if (enemy != null && done.Add(enemy))
                {
                    enemy.TakeDamage(damage);

                    var fb = hit.GetComponentInParent<BossHitFeedback>();
                    if (fb != null)
                    {
                        Vector3 point = hit.ClosestPoint(transform.position);
                        fb.Play(point, transform.position - point);
                    }
                }
            }
        }

        if (explosionEffect != null)
            Instantiate(explosionEffect, transform.position, Quaternion.identity);

        if (explosionSound != null)
        {
            GameObject soundObject = new GameObject("Mine Explosion Sound");
            AudioSource speaker = soundObject.AddComponent<AudioSource>();

            speaker.clip = explosionSound;
            speaker.Play();

            Destroy(soundObject, explosionSound.length + 0.1f);
        }

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, blastRadius);
    }
}