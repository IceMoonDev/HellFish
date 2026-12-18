using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraScaler : MonoBehaviour
{
    [Tooltip("La largeur exacte en unités Unity que vous souhaitez afficher à l'écran")]
    public float targetWidth = 18f;

    private Camera cam;

    void Awake()
    {
        cam = GetComponent<Camera>();
        UpdateCameraSize();
    }

    // Utile dans l'éditeur pour voir le résultat en direct quand vous changez de résolution
    void Update()
    {
        UpdateCameraSize();
    }

    void UpdateCameraSize()
    {
        float screenRatio = (float)Screen.width / (float)Screen.height;
        
        // Formule : Taille Orthographique = (Largeur voulue / Ratio de l'écran) / 2
        cam.orthographicSize = (targetWidth / screenRatio) / 2f;
    }
}