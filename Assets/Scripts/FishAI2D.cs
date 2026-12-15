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

    [Header("Visuel")]
    [SerializeField] private float rotationSpeed = 6f;
    [SerializeField] private SpriteRenderer spriteRenderer;

    private NavMeshAgent agent;
    private float waitTimer;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();

        // OBLIGATOIRE en 2D : empêche Unity de tourner le sprite à plat sur l'axe 3D
        agent.updateRotation = false;
        agent.updateUpAxis = false;

        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void Start()
    {
        PickNewDestination();
    }

    private void Update()
    {
        // Choisir une nouvelle destination quand le poisson arrive (ou se bloque)
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f)
        {
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0f)
            {
                PickNewDestination();
            }
        }

        UpdateVisualRotation();
    }

    private void PickNewDestination()
    {
        Vector2 randomDirection = Random.insideUnitCircle * wanderRadius;
        Vector3 targetPoint = transform.position + new Vector3(randomDirection.x, randomDirection.y, 0f);

        // Vérifie que le point tiré au hasard est bien sur la zone navigable
        if (NavMesh.SamplePosition(targetPoint, out NavMeshHit hit, wanderRadius, NavMesh.AllAreas))
        {
            // Force Z à 0 pour rester strictement dans le plan 2D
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
}
