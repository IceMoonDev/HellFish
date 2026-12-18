using UnityEngine;
using System.Collections;

public class Trash : MonoBehaviour
{
    [Header("Effet de vitesse")]
    [SerializeField, Range(0f, 1f)] private float buffChance = 0.7f;
    [SerializeField] private float buffAmount = 2f;
    [SerializeField] private float debuffAmount = 1.5f;
    [SerializeField] private float effectDuration = 5f;
    [SerializeField] private float shrinkDuration = 0.5f;

    [Header("Détection")]
    [SerializeField] private float eatRadius = 1.5f;

    private bool isBeingEaten = false;
    private FishController2D player;

    private void Start()
    {
        player = FindAnyObjectByType<FishController2D>();
        if (player == null)
            Debug.LogError("Trash : aucun FishController2D trouvé dans la scène !");
    }

    private void Update()
    {
        if (isBeingEaten || player == null) return;

        if (Vector3.Distance(transform.position, player.transform.position) <= eatRadius)
            Eat();
    }

    private void Eat()
    {
        isBeingEaten = true;

        bool isBuff = Random.value < buffChance;
        float effect = isBuff ? buffAmount : -debuffAmount;

        Debug.Log("Trash mangé : " + (isBuff ? "BUFF" : "DEBUFF"));

        TemporarySpeedEffect.Apply(player, effect, effectDuration);
        SpeedChangeSign.Spawn(player.transform.position + Vector3.up * 1.5f, isBuff);

        StartCoroutine(ShrinkAndDestroy());
    }

    private IEnumerator ShrinkAndDestroy()
    {
        Vector3 originalScale = transform.localScale;
        float elapsed = 0f;

        while (elapsed < shrinkDuration)
        {
            transform.localScale = Vector3.Lerp(originalScale, Vector3.zero, elapsed / shrinkDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, eatRadius);
    }
}