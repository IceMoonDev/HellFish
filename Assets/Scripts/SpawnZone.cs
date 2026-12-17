using UnityEngine;

public class SpawnZone : MonoBehaviour
{
    [SerializeField]
    private GameObject Trash;
    [SerializeField]
    private Vector3 zoneSize;

    [SerializeField] private float TrashInterval = 6f;

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.E))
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
}
