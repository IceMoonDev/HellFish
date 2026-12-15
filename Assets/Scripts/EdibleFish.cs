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
            Instantiate(bloodVfxPrefab, transform.position, Quaternion.identity);

        Destroy(gameObject);
        return bloodValue;
    }
}
