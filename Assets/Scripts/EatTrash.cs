using Unity.VisualScripting;
using UnityEngine;

public class Trash : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == "Capsule")

        {
            Debug.Log("Trash eat !");
            Destroy(gameObject);
        }
    }
}
