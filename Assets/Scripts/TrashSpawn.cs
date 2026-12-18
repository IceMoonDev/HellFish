using UnityEngine;
using UnityEngine.AI;

public class SpawnZone : MonoBehaviour
{
    [SerializeField] private GameObject Trash;
    [SerializeField] private Vector3 zoneSize = new Vector3(5, 5, 5);
    [SerializeField] private float spawnInterval = 1.5f;
    [SerializeField] private int maxTrash = 10;

    [Header("NavMesh")]
    [SerializeField] private float sampleDistance = 2f;   // distance max pour trouver le NavMesh
    [SerializeField] private int maxAttempts = 10;        // essais avant d'abandonner
    [SerializeField] private float heightOffset = 0f;     // décalage vertical au-dessus du NavMesh

    private float spawnTimer;

    private void Start()
    {
        spawnTimer = 0f;
        if (Trash == null)
            Debug.LogError("Trash prefab n'est pas assigné !");
    }

    private void Update()
    {
        spawnTimer -= Time.deltaTime;
        if (spawnTimer > 0f) return;

        int currentTrashCount = GameObject.FindGameObjectsWithTag("Trash").Length;
        if (currentTrashCount < maxTrash)
            SpawnTrash();

        spawnTimer = spawnInterval;
    }

    private bool TryGetRandomNavMeshPoint(out Vector3 result)
    {
        for (int i = 0; i < maxAttempts; i++)
        {
            Vector3 randomPoint = new Vector3(
                Random.Range(transform.position.x - zoneSize.x / 2, transform.position.x + zoneSize.x / 2),
                Random.Range(transform.position.y - zoneSize.y / 2, transform.position.y + zoneSize.y / 2),
                Random.Range(transform.position.z - zoneSize.z / 2, transform.position.z + zoneSize.z / 2)
            );

            if (NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, sampleDistance, NavMesh.AllAreas))
            {
                result = hit.position + Vector3.up * heightOffset;
                return true;
            }
        }

        result = Vector3.zero;
        return false;
    }

    private void SpawnTrash()
    {
        if (!TryGetRandomNavMeshPoint(out Vector3 spawnPosition))
        {
            Debug.LogWarning("Aucun point NavMesh trouvé dans la zone.");
            return;
        }

        GameObject instantiated = Instantiate(Trash, spawnPosition, Quaternion.identity);
        instantiated.tag = "Trash";
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, zoneSize);
    }
}