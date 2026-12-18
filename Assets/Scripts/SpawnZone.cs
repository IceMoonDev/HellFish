using System.Collections;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class SpawnZone : MonoBehaviour
{
    [SerializeField]
    private GameObject Trash;
    [SerializeField]
    private Vector3 zoneSize;

    [SerializeField] private float TrashInterval = 15f;

    void Update()
    {
        {
            GameObject instantiated = Instantiate(Trash);

            instantiated.transform.position = new Vector3(
                UnityEngine.Random.Range(transform.position.x - zoneSize.x / 2, transform.position.x + zoneSize.x / 2),
                UnityEngine.Random.Range(transform.position.y - zoneSize.y / 2, transform.position.y + zoneSize.y / 2),
                UnityEngine.Random.Range(transform.position.z - zoneSize.z / 2, transform.position.z + zoneSize.z / 2)
                );
        }
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, zoneSize);
    }

    public class GenerateEnemies : MonoBehaviour
    {
        [Header("Spawning Properties")]
        public GameObject Trash;
        public Vector3 spawnPoint;
        public int maxEnemies = 10;
        public int minEnemies = 1;

        public float spawnDelay = 5f;
        private float spawnTimer = 30f;

        public int EnemyCount => GameObject.FindGameObjectsWithTag("Trash").Length;

        private void Start()
        {
            spawnTimer = 30f;
        }
        private void Uptade()
        { spawnTimer -= Time.deltaTime;
        }
               
        }
    }

