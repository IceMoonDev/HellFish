using UnityEngine;

public class MinimapFishIcon : MonoBehaviour
{
    [SerializeField] private GameObject iconObject;
    [SerializeField] private float checkInterval = 0.1f;
    [SerializeField] private float spotMemoryDuration = 1f; // Temps avant disparition après perte de vue

    private PlayerVision playerVision;
    private float nextCheckTime;
    private float lastSeenTime = -999f;

    private void Start()
    {
        playerVision = FindAnyObjectByType<PlayerVision>();

        if (iconObject != null)
            iconObject.SetActive(false);
    }

    private void Update()
    {
        if (playerVision == null || iconObject == null) return;
        if (Time.time < nextCheckTime) return;

        nextCheckTime = Time.time + checkInterval;

        if (playerVision.CanSee(transform.position))
        {
            lastSeenTime = Time.time;
            if (!iconObject.activeSelf)
                iconObject.SetActive(true);
        }
        else if (iconObject.activeSelf && Time.time - lastSeenTime >= spotMemoryDuration)
        {
            iconObject.SetActive(false);
        }
    }
}
