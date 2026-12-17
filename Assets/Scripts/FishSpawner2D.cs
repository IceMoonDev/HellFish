using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[System.Serializable]
public class FishSpawnEntry
{
    public string label; // Optionnel : ex. "Commun", "Rare", "Épique" pour la lisibilité dans l'Inspector
    public GameObject prefab;
    [Min(0f)] public float spawnWeight = 10f;
}

public class FishSpawner2D : MonoBehaviour
{
    [Header("Espèces et raretés")]
    [SerializeField] private FishSpawnEntry[] fishPool;

    [Header("Quantité et rythme")]
    [SerializeField] private int initialFishCount = 5;
    [SerializeField] private int maxFishCount = 12;
    [SerializeField] private float spawnInterval = 3f;

    [Header("Zone de spawn (centrée sur cet objet)")]
    [SerializeField] private Vector2 spawnAreaSize = new Vector2(30f, 20f);
    [SerializeField] private float navMeshSearchRadius = 3f;
    [SerializeField] private int maxAttemptsPerSpawn = 10;

    [Header("Sécurité joueur")]
    [SerializeField] private Transform player;
    [SerializeField] private float minDistanceFromPlayer = 6f;

    private readonly List<GameObject> activeFish = new List<GameObject>();
    private float spawnTimer;

    // Ajoute ce champ en haut de la classe FishSpawner2D
    private NavMeshPath testPath;

    private void Awake()
    {
        testPath = new NavMeshPath();
    }

    private void Start()
    {
        for (int i = 0; i < initialFishCount; i++)
        {
            TrySpawnFish();
        }

        spawnTimer = spawnInterval;
    }

    private void Update()
    {
        activeFish.RemoveAll(fish => fish == null);

        if (activeFish.Count >= maxFishCount) return;

        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f)
        {
            TrySpawnFish();
            spawnTimer = spawnInterval;
        }
    }

    private void TrySpawnFish()
    {
        GameObject prefabToSpawn = PickWeightedPrefab();
        if (prefabToSpawn == null) return;

        for (int attempt = 0; attempt < maxAttemptsPerSpawn; attempt++)
        {
            float randomX = transform.position.x + Random.Range(-spawnAreaSize.x * 0.5f, spawnAreaSize.x * 0.5f);
            float randomY = transform.position.y + Random.Range(-spawnAreaSize.y * 0.5f, spawnAreaSize.y * 0.5f);
            Vector3 randomPoint = new Vector3(randomX, randomY, 0f);

            if (!NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, navMeshSearchRadius, NavMesh.AllAreas))
                continue;

            Vector3 spawnPos = new Vector3(hit.position.x, hit.position.y, 0f);

            if (player != null && Vector2.Distance(spawnPos, player.position) < minDistanceFromPlayer)
                continue;

            // Vérifie que le point de spawn est dans la même zone d'eau que le joueur (pas dans un îlot isolé)
            Vector3 referencePos = player != null ? player.position : transform.position;
            if (!NavMesh.CalculatePath(referencePos, spawnPos, NavMesh.AllAreas, testPath)
                || testPath.status != NavMeshPathStatus.PathComplete)
            {
                continue;
            }


            GameObject spawned = Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);
            activeFish.Add(spawned);
            return;
        }
    }

    private GameObject PickWeightedPrefab()
    {
        if (fishPool == null || fishPool.Length == 0) return null;

        float totalWeight = 0f;
        foreach (FishSpawnEntry entry in fishPool)
        {
            if (entry.prefab != null && entry.spawnWeight > 0f)
                totalWeight += entry.spawnWeight;
        }

        if (totalWeight <= 0f) return null;

        float roll = Random.Range(0f, totalWeight);
        float cumulative = 0f;

        foreach (FishSpawnEntry entry in fishPool)
        {
            if (entry.prefab == null || entry.spawnWeight <= 0f) continue;

            cumulative += entry.spawnWeight;
            if (roll <= cumulative)
                return entry.prefab;
        }

        return null;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0f, 1f, 0.5f, 0.25f);
        Gizmos.DrawCube(transform.position, new Vector3(spawnAreaSize.x, spawnAreaSize.y, 0.1f));

        Gizmos.color = new Color(0f, 1f, 0.5f, 1f);
        Gizmos.DrawWireCube(transform.position, new Vector3(spawnAreaSize.x, spawnAreaSize.y, 0.1f));
    }
}
