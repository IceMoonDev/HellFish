using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class FishAI2D : MonoBehaviour
{
    [Header("Navigation autonome")]
    [SerializeField] private float wanderRadius = 8f;
    [SerializeField] private float minWaitTime = 0.5f;
    [SerializeField] private float maxWaitTime = 2.5f;
    [SerializeField] private float rotationOffset = -90f;

    [Header("Fuite (selon la rareté)")]
    [Range(0f, 1f)]
    [SerializeField] private float fleeChance = 0.5f;         // Probabilité que CE poisson soit peureux
    [SerializeField] private float detectionRadius = 5f;      // Distance à laquelle il repère le joueur
    [SerializeField] private float safeDistance = 8f;         // Distance à laquelle il se calme
    [SerializeField] private float fleeDistance = 6f;         // Distance du point de fuite visé
    [SerializeField] private float fleeSpeedMultiplier = 1.6f; // Multiplicateur de la vitesse de base du NavMeshAgent
    [SerializeField] private float fleeUpdateInterval = 0.25f;

    [Header("Visuel")]
    [SerializeField] private float rotationSpeed = 6f;
    [SerializeField] private SpriteRenderer spriteRenderer;

    private NavMeshAgent agent;
    private Transform player;
    private float baseSpeed;
    private float waitTimer;
    private float fleeTimer;

    private bool canFlee;
    private bool isFleeing;

    // Angles testés si la fuite tout droit mène dans un mur
    private static readonly float[] EscapeAngles = { 0f, 45f, -45f, 90f, -90f, 135f, -135f };

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        baseSpeed = agent.speed;

        // OBLIGATOIRE en 2D
        agent.updateRotation = false;
        agent.updateUpAxis = false;

        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void Start()
    {
        // Tirage aléatoire de la volonté de fuir à l'apparition du poisson
        canFlee = Random.value < fleeChance;

        // Trouve automatiquement le joueur dans la scène
        FishController2D playerController = FindAnyObjectByType<FishController2D>();
        if (playerController != null)
            player = playerController.transform;

        if (!agent.isOnNavMesh)
        {
            if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 5f, NavMesh.AllAreas))
                agent.Warp(hit.position);
            else
                return;
        }

        PickNewDestination();
    }

    private void Update()
    {
        if (!agent.isOnNavMesh) return;

        UpdateFleeState();

        if (isFleeing)
        {
            fleeTimer -= Time.deltaTime;
            if (fleeTimer <= 0f)
            {
                PickFleeDestination();
                fleeTimer = fleeUpdateInterval;
            }
        }
        else if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f)
        {
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0f)
            {
                PickNewDestination();
            }
        }

        UpdateVisualRotation();
    }

    private void UpdateFleeState()
    {
        if (!canFlee || player == null) return;

        float distToPlayer = Vector2.Distance(transform.position, player.position);

        if (!isFleeing && distToPlayer <= detectionRadius)
        {
            isFleeing = true;
            agent.speed = baseSpeed * fleeSpeedMultiplier;
            fleeTimer = 0f; // Recalcule immédiatement la direction de fuite
        }
        else if (isFleeing && distToPlayer >= safeDistance)
        {
            isFleeing = false;
            agent.speed = baseSpeed;
            PickNewDestination();
        }
    }

    private void PickFleeDestination()
    {
        Vector2 awayDir = ((Vector2)transform.position - (Vector2)player.position).normalized;
        if (awayDir.sqrMagnitude < 0.001f)
            awayDir = Random.insideUnitCircle.normalized;

        // Teste d'abord la fuite à l'opposé, puis en biais si un mur bloque
        foreach (float angle in EscapeAngles)
        {
            Vector2 testDir = RotateVector2(awayDir, angle);
            Vector3 candidate = transform.position + new Vector3(testDir.x, testDir.y, 0f) * fleeDistance;

            if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, 2f, NavMesh.AllAreas))
            {
                Vector3 dest2D = new Vector3(hit.position.x, hit.position.y, 0f);

                // Vérifie que ce point nous éloigne réellement du joueur
                if (Vector2.Distance(dest2D, player.position) > Vector2.Distance(transform.position, player.position))
                {
                    agent.SetDestination(dest2D);
                    return;
                }
            }
        }

        // Dernier recours si complètement acculé dans un cul-de-sac
        PickNewDestination();
    }

    private void PickNewDestination()
    {
        Vector2 randomDirection = Random.insideUnitCircle * wanderRadius;
        Vector3 targetPoint = transform.position + new Vector3(randomDirection.x, randomDirection.y, 0f);

        if (NavMesh.SamplePosition(targetPoint, out NavMeshHit hit, wanderRadius, NavMesh.AllAreas))
        {
            Vector3 destination2D = new Vector3(hit.position.x, hit.position.y, 0f);
            agent.SetDestination(destination2D);
            waitTimer = Random.Range(minWaitTime, maxWaitTime);
        }
    }

    private void UpdateVisualRotation()
    {
        Vector2 velocity = agent.velocity;
        if (velocity.sqrMagnitude < 0.05f) return;

        float targetAngle = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg + rotationOffset;
        float smoothAngle = Mathf.LerpAngle(transform.eulerAngles.z, targetAngle, rotationSpeed * Time.deltaTime);
        transform.rotation = Quaternion.Euler(0f, 0f, smoothAngle);

        if (spriteRenderer != null && Mathf.Abs(velocity.x) > 0.05f)
            spriteRenderer.flipY = velocity.x < 0f;
    }

    private static Vector2 RotateVector2(Vector2 v, float degrees)
    {
        float rad = degrees * Mathf.Deg2Rad;
        float cos = Mathf.Cos(rad);
        float sin = Mathf.Sin(rad);
        return new Vector2(v.x * cos - v.y * sin, v.x * sin + v.y * cos);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, safeDistance);
    }
}
