
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class RandomSpriteMovement : MonoBehaviour
{
    [Header("Zone de déplacement")]
    public Transform zoneCenter;
    public Vector2 zoneSize = new Vector2(10f, 4f);

    [Header("Vitesse")]
    public float minSpeed = 1f;
    public float maxSpeed = 3f;

    [Header("Temps d'attente")]
    public float minWait = 0.2f;
    public float maxWait = 1.5f;

    [Header("Orientation")]
    public bool spriteFacesRight = true;

    private Vector3 target;
    private Vector3 initialCenter;
    private float speed;
    private float waitTimer;
    private SpriteRenderer sprite;

    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        initialCenter = transform.position;
        ChooseTarget();
    }

    void Update()
    {
        if (waitTimer > 0)
        {
            waitTimer -= Time.deltaTime;
            return;
        }

        float direction = target.x - transform.position.x;

        if (Mathf.Abs(direction) > 0.01f)
        {
            sprite.flipX = spriteFacesRight
                ? direction < 0
                : direction > 0;
        }

        transform.position = Vector3.MoveTowards(
            transform.position,
            target,
            speed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, target) < 0.01f)
        {
            waitTimer = Random.Range(minWait, maxWait);
            ChooseTarget();
        }
    }

    void ChooseTarget()
    {
        Vector3 center = zoneCenter != null
            ? zoneCenter.position
            : initialCenter;

        target = new Vector3(
            center.x + Random.Range(
                -zoneSize.x / 2f, zoneSize.x / 2f),
            Mathf.Clamp(transform.position.y,
                center.y - zoneSize.y / 2f,
                center.y + zoneSize.y / 2f),
            transform.position.z
        );

        speed = Random.Range(minSpeed, maxSpeed);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;

        Vector3 center = zoneCenter != null
            ? zoneCenter.position
            : Application.isPlaying
                ? initialCenter
                : transform.position;

        Gizmos.DrawWireCube(
            center,
            new Vector3(zoneSize.x, zoneSize.y, 0.1f)
        );
    }
}
