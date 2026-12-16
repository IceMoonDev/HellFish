using UnityEngine;

public class EdibleFish : MonoBehaviour
{
    [Header("Récompenses")]
    [SerializeField] private int bloodValue = 10;
    [SerializeField] private float timeBonus = 2f;

    [Header("Effet visuel (Optionnel)")]
    [SerializeField] private GameObject bloodVfxPrefab;
    [SerializeField] private float vfxDuration = 0.5f;

    private bool isEaten;

    public bool TryConsume(out int blood, out float time)
    {
        if (isEaten)
        {
            blood = 0;
            time = 0f;
            return false;
        }

        isEaten = true;

        if (bloodVfxPrefab != null)
        {
            GameObject vfx = Instantiate(bloodVfxPrefab, transform.position, Quaternion.identity);
            Destroy(vfx, vfxDuration);
        }

        blood = bloodValue;
        time = timeBonus;
        Destroy(gameObject);
        return true;
    }
}
