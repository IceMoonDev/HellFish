using UnityEngine;

public class MinimapFollow : MonoBehaviour
{
    [Header("Cible à suivre")]
    [SerializeField] private Transform target;
    [SerializeField] private float cameraZ = -20f;

    [Header("Limites de la carte (Optionnel)")]
    [SerializeField] private bool clampToBounds = false;
    [SerializeField] private Vector2 minBounds = new Vector2(-30f, -20f);
    [SerializeField] private Vector2 maxBounds = new Vector2(30f, 20f);

    private void LateUpdate()
    {
        if (target == null) return;

        float targetX = target.position.x;
        float targetY = target.position.y;

        if (clampToBounds)
        {
            targetX = Mathf.Clamp(targetX, minBounds.x, maxBounds.x);
            targetY = Mathf.Clamp(targetY, minBounds.y, maxBounds.y);
        }

        transform.position = new Vector3(targetX, targetY, cameraZ);
    }
}
