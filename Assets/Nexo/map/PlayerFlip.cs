
using UnityEngine;

public class PlayerFlip : MonoBehaviour
{
    [SerializeField] private Transform visual;
    [SerializeField] private float sensitivity = 0.001f;

    private Vector3 lastPosition;
    private Vector3 initialScale;

    void Start()
    {
        lastPosition = transform.position;
        initialScale = visual.localScale;
    }

    void LateUpdate()
    {
        float movementX = transform.position.x - lastPosition.x;

        if (movementX > sensitivity)
        {
            // Déplacement vers la droite : miroir
            visual.localScale = new Vector3(
                -Mathf.Abs(initialScale.x),
                initialScale.y,
                initialScale.z
            );
        }
        else if (movementX < -sensitivity)
        {
            // Déplacement vers la gauche : normal
            visual.localScale = new Vector3(
                Mathf.Abs(initialScale.x),
                initialScale.y,
                initialScale.z
            );
        }

        lastPosition = transform.position;
    }
}
