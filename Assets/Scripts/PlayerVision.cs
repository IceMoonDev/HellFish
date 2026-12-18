using UnityEngine;

public class PlayerVision : MonoBehaviour
{
    [Header("Champ de vision")]
    [SerializeField] private float visionRange = 12f;
    [Range(0f, 360f)]
    [SerializeField] private float visionAngle = 110f; // Angle total du cône (360 = vision tout autour)
    [SerializeField] private float closeProximityRadius = 2.5f; // Détecte même derrière si très proche
    [SerializeField] private float facingAngleOffset = 0f; // Mets 90 si ton sprite regarde vers le haut

    [Header("Obstacles 3D")]
    [SerializeField] private LayerMask wallLayer;

    public bool CanSee(Vector3 targetPosition)
    {
        Vector3 origin = new Vector3(transform.position.x, transform.position.y, 0f);
        Vector3 target = new Vector3(targetPosition.x, targetPosition.y, 0f);
        Vector3 toTarget = target - origin;
        float distance = toTarget.magnitude;

        // 1. Trop loin
        if (distance > visionRange)
            return false;

        // 2. Hors du cône de vision (sauf s'il est dans le rayon de proximité immédiate)
        if (distance > closeProximityRadius && visionAngle < 360f)
        {
            Vector2 forward = GetFacingDirection();
            float angle = Vector2.Angle(forward, toTarget);
            if (angle > visionAngle * 0.5f)
                return false;
        }

        // 3. Ligne de vue bloquée par un mur 3D (Mesh Collider)
        if (distance > 0.01f && Physics.Raycast(origin, toTarget.normalized, distance, wallLayer))
            return false;

        return true;
    }

    private Vector2 GetFacingDirection()
    {
        float rad = (transform.eulerAngles.z + facingAngleOffset) * Mathf.Deg2Rad;
        return new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
    }

    // Affiche le cône de vision dans la vue Scene pour régler facilement l'orientation
    private void OnDrawGizmosSelected()
    {
        Vector3 origin = new Vector3(transform.position.x, transform.position.y, 0f);

        Gizmos.color = new Color(0f, 1f, 0.4f, 0.5f);
        Gizmos.DrawWireSphere(origin, closeProximityRadius);

        Vector2 forward = GetFacingDirection();
        float halfAngle = visionAngle * 0.5f;
        Vector3 leftDir = Quaternion.Euler(0f, 0f, halfAngle) * forward;
        Vector3 rightDir = Quaternion.Euler(0f, 0f, -halfAngle) * forward;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(origin, origin + leftDir * visionRange);
        Gizmos.DrawLine(origin, origin + rightDir * visionRange);
    }
}
