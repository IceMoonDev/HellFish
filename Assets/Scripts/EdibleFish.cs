using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class EdibleFish : MonoBehaviour
{
    [Header("Vie")]
    [SerializeField] private int maxHealth = 30;
    [SerializeField] private Transform healthBarRoot; // Le Canvas de la barre de vie
    [SerializeField] private Image healthFillImage;   // L'image rouge en mode Filled
    [SerializeField] private float healthBarOffsetY = 0.8f;

    [Header("Récompenses à la mort")]
    [SerializeField] private int bloodValue = 10;
    [SerializeField] private float timeBonus = 2f;

    [Header("Feedback visuel")]
    [SerializeField] private DamagePopup damagePopupPrefab;
    [SerializeField] private GameObject bloodVfxPrefab;
    [SerializeField] private float vfxDuration = 0.5f;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Color hitFlashColor = Color.red;

    private int currentHealth;
    private bool isDead;
    private Color originalColor;

    private void Awake()
    {
        currentHealth = maxHealth;

        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;

        if (healthBarRoot != null)
            healthBarRoot.gameObject.SetActive(false); // Cachée tant que le poisson a 100% de ses PV
    }

    private void LateUpdate()
    {
        // Maintient la barre de vie horizontale au-dessus du poisson même quand il tourne
        if (healthBarRoot != null && healthBarRoot.gameObject.activeSelf)
        {
            healthBarRoot.position = transform.position + Vector3.up * healthBarOffsetY;
            healthBarRoot.rotation = Quaternion.identity;
        }
    }

    // Retourne true si le coup a tué le poisson
    public bool TakeDamage(int damage, out int blood, out float time)
    {
        blood = 0;
        time = 0f;

        if (isDead || damage <= 0) return false;

        currentHealth -= damage;

        if (damagePopupPrefab != null)
        {
            DamagePopup popup = Instantiate(damagePopupPrefab, transform.position, Quaternion.identity);
            popup.Setup(damage);
        }

        if (currentHealth <= 0)
        {
            Die(out blood, out time);
            return true;
        }

        UpdateHealthBar();

        if (spriteRenderer != null)
        {
            StopAllCoroutines();
            StartCoroutine(HitFlash());
        }

        return false;
    }

    private void UpdateHealthBar()
    {
        if (healthBarRoot != null && !healthBarRoot.gameObject.activeSelf)
            healthBarRoot.gameObject.SetActive(true);

        if (healthFillImage != null)
            healthFillImage.fillAmount = Mathf.Clamp01((float)currentHealth / maxHealth);
    }

    private void Die(out int blood, out float time)
    {
        isDead = true;

        if (bloodVfxPrefab != null)
        {
            GameObject vfx = Instantiate(bloodVfxPrefab, transform.position, Quaternion.identity);
            Destroy(vfx, vfxDuration);
        }

        blood = bloodValue;
        time = timeBonus;
        Destroy(gameObject);
    }

    private IEnumerator HitFlash()
    {
        spriteRenderer.color = hitFlashColor;
        yield return new WaitForSeconds(0.08f);
        spriteRenderer.color = originalColor;
    }
}
