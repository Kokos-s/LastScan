using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class RoverDiscCarry : MonoBehaviour
{
    [SerializeField] private Transform holdPoint;
    [SerializeField] private float pickupRadius = 8f;
    [SerializeField] private float pickupTime = 0.3f;
    [SerializeField] private RoverGripper gripper;   
    [SerializeField] private float rockThrowSpeed = 25f;
    [SerializeField] private float rockMinFlightTime = 0.7f;
    [SerializeField] private float rockThrowDistance = 60f;
    [SerializeField] private float rockAimAssistAngle = 35f;   
    [SerializeField] private float aimAssistAngle = 12f;       
    [SerializeField] private float aimYawOffset = 0f;
    [SerializeField] private float rockLeadFactor = 1f;        
    [SerializeField] private float maxBossSpeedForLead = 40f;  
    [SerializeField] private bool highlightEnabled = true;
    [SerializeField] private Color highlightColor = new Color(1f, 0.6f, 0.15f);
    [SerializeField] private float highlightIntensity = 2.5f;
    [SerializeField] private float highlightPulseSpeed = 5f;

    private RoverHealth health;
    private RobotController controller;
    private BossDisc heldDisc;
    private RockProjectile heldRock;
    private bool picking;
    private PickupHighlight currentHighlight;

   
    private Transform bossTr;
    private Collider bossCol;
    private Vector3 lastBossPos;
    private Vector3 bossVelocity;
    private bool hasLastBossPos;

    private void Awake()
    {
        health = GetComponent<RoverHealth>();
        controller = GetComponent<RobotController>();
        if (gripper == null) gripper = GetComponentInChildren<RoverGripper>();
    }

    private void OnDisable()
    {
        SetHighlight(null);
        if (gripper != null) gripper.Open();
    }

    private void Update()
    {
        TrackBoss();

        if (health != null && health.IsDead)
        {
            SetHighlight(null);
            if (gripper != null) gripper.Open();
            return;
        }

        if (heldRock == null && heldDisc == null && !picking && gripper != null)
            gripper.Open();

        UpdateHighlight();

        if (controller != null && controller.IsBusy) return;
        if (picking) return;
        if (Mouse.current == null || !Mouse.current.rightButton.wasPressedThisFrame) return;

        if (heldDisc != null) ThrowDisc();
        else if (heldRock != null) ThrowRock();
        else TryPickup();
    }

    
    private void TrackBoss()
    {
        if (bossTr == null)
        {
            var b = GameObject.FindGameObjectWithTag("Boss");
            if (b == null) { hasLastBossPos = false; return; }
            bossTr = b.transform;
            bossCol = b.GetComponent<Collider>();
            hasLastBossPos = false;
        }

        if (!bossTr.gameObject.activeInHierarchy) { hasLastBossPos = false; return; }

        Vector3 pos = bossTr.position;
        if (hasLastBossPos && Time.deltaTime > 0.0001f)
        {
            Vector3 v = (pos - lastBossPos) / Time.deltaTime;
            v.y = 0f;
            bossVelocity = Vector3.Lerp(bossVelocity, v, 0.25f);
        }
        lastBossPos = pos;
        hasLastBossPos = true;
    }

    
    private void UpdateHighlight()
    {
        if (!highlightEnabled || picking || heldDisc != null || heldRock != null)
        {
            SetHighlight(null);
            return;
        }

        FindNearestPickup(out BossDisc disc, out RockProjectile rock);

        GameObject target = disc != null ? disc.gameObject : (rock != null ? rock.gameObject : null);
        if (target == null)
        {
            SetHighlight(null);
            return;
        }

        var hl = target.GetComponent<PickupHighlight>();
        if (hl == null) hl = target.AddComponent<PickupHighlight>();
        hl.Configure(highlightColor, highlightIntensity, highlightPulseSpeed);
        SetHighlight(hl);
    }

    private void SetHighlight(PickupHighlight next)
    {
        if (next == currentHighlight) return;
        if (currentHighlight != null) currentHighlight.SetHighlighted(false);
        currentHighlight = next;
        if (currentHighlight != null) currentHighlight.SetHighlighted(true);
    }

    private void FindNearestPickup(out BossDisc bestDisc, out RockProjectile bestRock)
    {
        float bestDist = pickupRadius * pickupRadius;
        bestDisc = null;
        bestRock = null;

        foreach (var d in BossDisc.All)
        {
            if (d == null || !d.IsLying) continue;
            float dist = (d.transform.position - transform.position).sqrMagnitude;
            if (dist < bestDist) { bestDist = dist; bestDisc = d; bestRock = null; }
        }

        foreach (var r in RockProjectile.All)
        {
            if (r == null || !r.IsAvailableToPlayer) continue;
            float dist = (r.transform.position - transform.position).sqrMagnitude;
            if (dist < bestDist) { bestDist = dist; bestRock = r; bestDisc = null; }
        }
    }

    
    private Vector3 AimForward()
    {
        Vector3 f = Quaternion.Euler(0f, aimYawOffset, 0f) * transform.forward;
        f.y = 0f;
        return f.sqrMagnitude < 0.001f ? Vector3.forward : f.normalized;
    }

    private static Vector3 CenterOf(Transform t)
    {
        var c = t.GetComponent<Collider>();
        if (c == null) c = t.GetComponentInChildren<Collider>();
        return c != null ? c.bounds.center : t.position;
    }

    
    private bool TryGetTarget(Vector3 from, float angle, out Transform target, out Vector3 center)
    {
        target = null;
        center = Vector3.zero;
        if (angle <= 0f) return false;

        Vector3 fwd = AimForward();
        float bestAngle = angle;

        if (bossTr != null && bossTr.gameObject.activeInHierarchy)
            Consider(bossTr, from, fwd, ref bestAngle, ref target, ref center);

        foreach (var k in FindObjectsByType<KamikazeEnemy>(FindObjectsSortMode.None))
        {
            if (k == null || k.CurrentState == KamikazeEnemy.State.Dead) continue;
            Consider(k.transform, from, fwd, ref bestAngle, ref target, ref center);
        }

        return target != null;
    }

    private void Consider(Transform t, Vector3 from, Vector3 fwd,
                          ref float bestAngle, ref Transform best, ref Vector3 bestCenter)
    {
        Vector3 c = t == bossTr && bossCol != null ? bossCol.bounds.center : CenterOf(t);
        Vector3 to = c - from;
        to.y = 0f;

        float a = to.sqrMagnitude < 0.01f ? 0f : Vector3.Angle(fwd, to);
        if (a <= bestAngle)
        {
            bestAngle = a;
            best = t;
            bestCenter = c;
        }
    }
    private Vector3 VelocityOf(Transform t)
    {
        if (t == bossTr)
        {
            Vector3 v = bossVelocity;
            return v.magnitude > maxBossSpeedForLead ? Vector3.zero : v;
        }

        var agent = t.GetComponent<NavMeshAgent>();
        if (agent != null && agent.enabled && agent.isOnNavMesh)
        {
            Vector3 v = agent.velocity;
            v.y = 0f;
            return v;
        }
        return Vector3.zero;
    }
    private void TryPickup()
    {
        FindNearestPickup(out BossDisc disc, out RockProjectile rock);

        SetHighlight(null);

        if (disc != null) StartCoroutine(PickupDisc(disc));
        else if (rock != null) StartCoroutine(PickupRock(rock));
    }

    private IEnumerator PickupDisc(BossDisc disc)
    {
        picking = true;
        if (gripper != null) gripper.Open();

        disc.Hold();
        heldDisc = disc;

        Vector3 from = disc.transform.position;
        float t = 0f;
        while (t < pickupTime)
        {
            t += Time.deltaTime;
            disc.transform.position = Vector3.Lerp(from, holdPoint.position, t / pickupTime);
            yield return null;
        }
        disc.transform.SetParent(holdPoint);
        disc.transform.localPosition = Vector3.zero;

        if (gripper != null) gripper.Close();
        picking = false;
    }

    private IEnumerator PickupRock(RockProjectile rock)
    {
        picking = true;
        if (gripper != null) gripper.Open();

        rock.Grab();
        heldRock = rock;

        Vector3 from = rock.transform.position;
        float t = 0f;
        while (t < pickupTime)
        {
            t += Time.deltaTime;
            rock.transform.position = Vector3.Lerp(from, holdPoint.position, t / pickupTime);
            yield return null;
        }
        rock.transform.SetParent(holdPoint);
        rock.transform.localPosition = Vector3.zero;

        if (gripper != null) gripper.Close();
        picking = false;
    }
    private void ThrowDisc()
    {
        Vector3 from = heldDisc.transform.position;
        Vector3 dir = TryGetTarget(from, aimAssistAngle, out Transform tgt, out Vector3 center)
            ? center - from
            : AimForward();

        heldDisc.LaunchByPlayer(dir);
        heldDisc = null;
        if (gripper != null) gripper.Open();
    }

    private void ThrowRock()
    {
        Vector3 start = heldRock.transform.position;

        Vector3 target;
        float flight;

        if (TryGetTarget(start, rockAimAssistAngle, out Transform tgt, out Vector3 center))
        {
            Vector3 v = VelocityOf(tgt);

            target = center;
            flight = Mathf.Max(rockMinFlightTime, Vector3.Distance(start, target) / rockThrowSpeed);

            for (int i = 0; i < 3; i++)
            {
                target = center + v * (flight * rockLeadFactor);
                flight = Mathf.Max(rockMinFlightTime, Vector3.Distance(start, target) / rockThrowSpeed);
            }
        }
        else
        {
            target = start + AimForward() * rockThrowDistance;
            flight = Mathf.Max(rockMinFlightTime, Vector3.Distance(start, target) / rockThrowSpeed);
        }

        Vector3 velocity = (target - start - 0.5f * Physics.gravity * flight * flight) / flight;

        heldRock.ReleaseByPlayer(velocity);
        heldRock = null;
        if (gripper != null) gripper.Open();
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 p = holdPoint != null ? holdPoint.position : transform.position;
        Vector3 f = AimForward();

        Gizmos.color = Color.green;
        Gizmos.DrawLine(p, p + f * 40f);

        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(p, p + Quaternion.Euler(0f, rockAimAssistAngle, 0f) * f * 40f);
        Gizmos.DrawLine(p, p + Quaternion.Euler(0f, -rockAimAssistAngle, 0f) * f * 40f);

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(p, p + Quaternion.Euler(0f, aimAssistAngle, 0f) * f * 40f);
        Gizmos.DrawLine(p, p + Quaternion.Euler(0f, -aimAssistAngle, 0f) * f * 40f);

        Gizmos.color = new Color(1f, 0.6f, 0.15f, 0.6f);
        Gizmos.DrawWireSphere(transform.position, pickupRadius);
    }
}