using UnityEngine;

[RequireComponent(typeof(Camera))]
public class MinimapRefreshRate : MonoBehaviour
{
    [SerializeField] private float refreshRate = 20f; // 15 à 20 FPS suffisent largement

    private Camera minimapCam;
    private float timer;

    private void Awake()
    {
        minimapCam = GetComponent<Camera>();
        minimapCam.enabled = false; // Empêche le rendu automatique à chaque frame
    }

    private void LateUpdate()
    {
        timer += Time.unscaledDeltaTime;
        if (timer >= 1f / refreshRate)
        {
            timer = 0f;
            minimapCam.Render();
        }
    }
}
