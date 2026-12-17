using UnityEngine;

public class SpawnZone : MonoBehaviour
{
    [SerializeField]
    private GameObject Trash;

    [SerializeField]
    private Vector3 zoneSize = new Vector3(5, 5, 5);

    [SerializeField]
    private float spawnInterval = 1.5f;

    [SerializeField]
    private int maxTrash = 10;

    private float spawnTimer;

    private void Start()
    {
        spawnTimer = 0f;
        if (Trash == null)
        {
            Debug.LogError("Trash prefab n'est pas assigné !");
        }
    }

    private void Update()
    {
        spawnTimer -= Time.deltaTime;

        if (spawnTimer <= 0f)
        {
            int currentTrashCount = GameObject.FindGameObjectsWithTag("Trash").Length;
            Debug.Log($"Nombre d'objets Trash : {currentTrashCount}");

            if (currentTrashCount < maxTrash)
            {
                Debug.Log("Spawn Trash");
                SpawnTrash();
            }

            spawnTimer = spawnInterval;
        }
    }

    private void SpawnTrash()
    {
        Vector3 spawnPosition = new Vector3(
            Random.Range(transform.position.x - zoneSize.x / 2, transform.position.x + zoneSize.x / 2),
            Random.Range(transform.position.y - zoneSize.y / 2, transform.position.y + zoneSize.y / 2),
            Random.Range(transform.position.z - zoneSize.z / 2, transform.position.z + zoneSize.z / 2)
        );

        GameObject instantiated = Instantiate(Trash, spawnPosition, Quaternion.identity);
        instantiated.tag = "Trash";

        Debug.Log("Trash créé à la position " + spawnPosition);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, zoneSize);
    }
}
