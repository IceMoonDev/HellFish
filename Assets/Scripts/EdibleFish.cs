using UnityEngine;

public class EdibleFish : MonoBehaviour
{
    [Header("Récompense")]
    [SerializeField] private int bloodValue = 10;

    [Header("Effet visuel (Optionnel)")]
    [SerializeField] private GameObject bloodVfxPrefab;

    private bool isEaten;

    public int Consume()
    {
        if (isEaten) return 0;
        isEaten = true;

        if (bloodVfxPrefab != null)
        {
            GameObject vfx = Instantiate(bloodVfxPrefab, transform.position, Quaternion.identity);
            Destroy(vfx, 0.5f); // Remplace 0.5f par la durée réelle de ton clip .anim
        }


        Destroy(gameObject);
        return bloodValue;
    }
}
