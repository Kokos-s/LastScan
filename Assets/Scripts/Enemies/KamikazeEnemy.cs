using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Health))]
public class KamikazeEnemy : MonoBehaviour
{
    public enum State { Idle, Alert, Charge, Dead }
    [SerializeField] private float detectRange = 30f;
    [SerializeField] private float loseRange = 60f;
    [SerializeField] private bool requireLineOfSight = true;
    [SerializeField] private LayerMask sightObstacles;
    [SerializeField] private float eyeHeight = 1.5f;
    [SerializeField] private float loseSightTime = 2f;
    [SerializeField] private float alertTime = 0.5f;
    [SerializeField] private float alertPulseScale = 0.25f;
    [SerializeField] private float alertTurnSpeed = 15f;
    [SerializeField] private AudioClip alertClip;
    [SerializeField] private float chargeSpeed = 60f;
    [SerializeField] private float chargeAcceleration = 300f;
    [SerializeField] private float chargeAngularSpeed = 900f;
    [SerializeField] private float touchDistance = 1.5f;
    [SerializeField] private float explosionRadius = 12f;
    [SerializeField] private float explosionDamage = 3f;
    [SerializeField] private float knockback = 20f;
    [SerializeField] private bool explodeDamagesOnDeath = false;
    [SerializeField] private ParticleSystem explosionFx;
    [SerializeField] private float explosionFxScale = 4f;
    [SerializeField] private AudioClip explosionClip;
    [SerializeField] private float explosionVolume = 1f;
    [SerializeField] private float shakeAmplitude = 1.2f;
    [SerializeField] private float shakeRange = 60f;
    [SerializeField, Range(0f, 1f)] private float spatialBlend = 0.4f;   
    [SerializeField] private float soundMinDistance = 30f;
    [SerializeField] private float soundMaxDistance = 300f;
    [SerializeField] private AudioClip[] hitClips;
    [SerializeField] private Vector2 hitPitchRange = new Vector2(0.9f, 1.1f);
    [SerializeField] private float hitSoundVolume = 1f;
    [SerializeField] private ParticleSystem hitSparksPrefab;
    [SerializeField] private float hitSparkScale = 2f;
    [SerializeField] private float hitSparkOffset = 1f;

    private NavMeshAgent agent;
    private Health health;
    private Transform player;
    private Collider playerCol;
    private RoverHealth roverHealth;
    private Rigidbody playerBody;

    private State state;
    private Coroutine alertRoutine;
    private Vector3 baseScale;
    private float lostSightTimer;
    private float nextSightCheck;
    private bool canSee;

    public State CurrentState => state;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        health = GetComponent<Health>();
        baseScale = transform.localScale;
    }

    private void OnEnable()
    {
        if (health != null)
        {
            health.onDeath.AddListener(OnKilled);
            health.onDamaged.AddListener(OnDamaged);
        }
    }

    private void OnDisable()
    {
        if (health != null)
        {
            health.onDeath.RemoveListener(OnKilled);
            health.onDamaged.RemoveListener(OnDamaged);
        }
    }

    private bool ResolvePlayer()
    {
        if (player == null)
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p == null) return false;

            player = p.transform;
            playerCol = p.GetComponentInChildren<Collider>();
            roverHealth = p.GetComponentInParent<RoverHealth>();
            playerBody = p.GetComponentInParent<Rigidbody>();
        }
        return true;
    }
    private void PlaySound(AudioClip clip, Vector3 pos, float volume, float pitch = 1f)
    {
        if (clip == null) return;

        var go = new GameObject("KamikazeSound");
        go.transform.position = pos;
        var src = go.AddComponent<AudioSource>();
        src.clip = clip;
        src.spatialBlend = spatialBlend;
        src.rolloffMode = AudioRolloffMode.Linear;
        src.minDistance = soundMinDistance;
        src.maxDistance = soundMaxDistance;
        src.pitch = pitch;
        src.volume = volume;
        src.Play();
        Destroy(go, clip.length / Mathf.Max(0.1f, pitch) + 0.2f);
    }

    private void Update()
    {
        if (state == State.Dead) return;
        if (!ResolvePlayer()) return;

        if (roverHealth != null && roverHealth.IsDead)
        {
            if (state != State.Idle) GoIdle();
            return;
        }

        Vector3 flat = player.position - transform.position;
        flat.y = 0f;
        float dist = flat.magnitude;

        UpdateSight(dist);

        switch (state)
        {
            case State.Idle:
                if (dist <= detectRange && (!requireLineOfSight || canSee))
                    alertRoutine = StartCoroutine(AlertRoutine());
                break;

            case State.Charge:
                UpdateCharge(dist);
                break;
        }
    }

    private void UpdateSight(float dist)
    {
        if (Time.time < nextSightCheck) return;
        nextSightCheck = Time.time + 0.2f;

        if (!requireLineOfSight) { canSee = true; return; }
        if (dist > loseRange) { canSee = false; return; }

        int mask = sightObstacles.value != 0 ? sightObstacles.value : LayerMask.GetMask("Walls", "Columns");
        Vector3 eye = transform.position + Vector3.up * eyeHeight;
        Vector3 target = playerCol != null ? playerCol.bounds.center : player.position + Vector3.up;

        canSee = !Physics.Linecast(eye, target, mask, QueryTriggerInteraction.Ignore);
    }

    private IEnumerator AlertRoutine()
    {
        state = State.Alert;
        if (agent.isOnNavMesh)
        {
            agent.ResetPath();
            agent.isStopped = true;
        }

        PlaySound(alertClip, transform.position, 1f);

        float t = 0f;
        while (t < alertTime)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / alertTime);

            FacePlayer(alertTurnSpeed);

            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * Mathf.Lerp(15f, 45f, k));
            transform.localScale = baseScale * (1f + alertPulseScale * pulse * k);
            yield return null;
        }

        transform.localScale = baseScale;

        agent.speed = chargeSpeed;
        agent.acceleration = chargeAcceleration;
        agent.angularSpeed = chargeAngularSpeed;
        agent.stoppingDistance = 0f;
        if (agent.isOnNavMesh) agent.isStopped = false;

        lostSightTimer = 0f;
        alertRoutine = null;
        state = State.Charge;
    }

    private void UpdateCharge(float dist)
    {
        if (!agent.isOnNavMesh) return;

        if (dist > loseRange) { GoIdle(); return; }

        if (requireLineOfSight && !canSee)
        {
            lostSightTimer += Time.deltaTime;
            if (lostSightTimer > loseSightTime) { GoIdle(); return; }
        }
        else lostSightTimer = 0f;

        agent.SetDestination(player.position);

        float sqr = playerCol != null
            ? playerCol.bounds.SqrDistance(transform.position)
            : dist * dist;
        if (sqr <= touchDistance * touchDistance)
            Explode(true);
    }

    private void GoIdle()
    {
        if (alertRoutine != null)
        {
            StopCoroutine(alertRoutine);
            alertRoutine = null;
        }

        transform.localScale = baseScale;
        if (agent.isOnNavMesh)
        {
            agent.ResetPath();
            agent.isStopped = true;
        }
        state = State.Idle;
    }

    private void FacePlayer(float speed)
    {
        Vector3 dir = player.position - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.001f) return;

        transform.rotation = Quaternion.Slerp(
            transform.rotation, Quaternion.LookRotation(dir), speed * Time.deltaTime);
    }

    private void OnDamaged(float currentHealth)
    {
        if (state == State.Dead || currentHealth <= 0f) return;

        Vector3 center = transform.position + Vector3.up * eyeHeight;

        if (hitClips != null && hitClips.Length > 0)
        {
            var clip = hitClips[Random.Range(0, hitClips.Length)];
            PlaySound(clip, center, hitSoundVolume, Random.Range(hitPitchRange.x, hitPitchRange.y));
        }

        if (hitSparksPrefab != null)
        {
            Camera cam = Camera.main;
            Vector3 normal = cam != null ? (cam.transform.position - center).normalized : Vector3.up;

            var fx = Instantiate(hitSparksPrefab, center + normal * hitSparkOffset, Quaternion.LookRotation(normal));
            fx.transform.localScale *= hitSparkScale;
            fx.Play();
            Destroy(fx.gameObject, 3f);
        }
    }

    private void OnKilled()
    {
        Explode(explodeDamagesOnDeath);
    }

    private void Explode(bool dealDamage)
    {
        if (state == State.Dead) return;
        state = State.Dead;

        if (alertRoutine != null) StopCoroutine(alertRoutine);
        Vector3 center = transform.position + Vector3.up * eyeHeight;

        if (explosionFx != null)
        {
            var fx = Instantiate(explosionFx, center, Quaternion.identity);
            fx.transform.localScale *= explosionFxScale;
            fx.Play();
            Destroy(fx.gameObject, 4f);
        }

        PlaySound(explosionClip, center, explosionVolume);

        if (dealDamage)
        {
            var hits = Physics.OverlapSphere(center, explosionRadius, ~0, QueryTriggerInteraction.Ignore);
            var done = new HashSet<IDamageable>();

            foreach (var h in hits)
            {
                if (h.GetComponentInParent<KamikazeEnemy>() != null) continue;
                if (h.GetComponentInParent<BossController>() != null) continue;
                if (h.GetComponentInParent<DestructibleColumn>() != null) continue;

                var target = h.GetComponentInParent<IDamageable>();
                if (target == null || !done.Add(target)) continue;

                target.TakeImpactDamage(explosionDamage);

                if (target is RoverHealth && playerBody != null)
                {
                    Vector3 away = playerBody.worldCenterOfMass - center;
                    away.y = 0f;
                    if (away.sqrMagnitude < 0.01f) away = transform.forward;
                    playerBody.AddForce((away.normalized + Vector3.up * 0.2f).normalized * knockback,
                                        ForceMode.VelocityChange);
                }
            }
        }

        if (HitFeedbackFX.Instance != null && player != null &&
            Vector3.Distance(player.position, transform.position) <= shakeRange)
        {
            HitFeedbackFX.Instance.Shake(shakeAmplitude, 0.4f);
        }

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectRange);
        Gizmos.color = Color.gray;
        Gizmos.DrawWireSphere(transform.position, loseRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position + Vector3.up * eyeHeight, explosionRadius);
    }
}