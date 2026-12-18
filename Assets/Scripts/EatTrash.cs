using UnityEngine;
using System.Collections;

public class Trash : MonoBehaviour
{
    [Header("Effet de vitesse")]
    [SerializeField, Range(0f, 1f)] private float buffChance = 0.7f; // 70 % de buff, 30 % de débuff
    [SerializeField] private float buffAmount = 100f;
    [SerializeField] private float debuffAmount = 0f;
    [SerializeField] private float effectDuration = 5f;
    [SerializeField] private float shrinkDuration = 0.5f;

    [SerializeField] private GameObject speedChangeSignPrefab;

    private bool isBeingEaten = false;

    private void OnTriggerEnter(Collider other)
    {
        if (isBeingEaten) return;

        if (other.CompareTag("Player"))
        {
            FishController2D player = other.GetComponentInParent<FishController2D>();
            if (player != null)
            {
                bool isBuff = Random.value < buffChance;
                float effect = isBuff ? buffAmount : -debuffAmount;
                TemporarySpeedEffect.Apply(player, effect, effectDuration);
                ShowSpeedChangeSign(player.transform.position, isBuff);

                ShowSpeedChangeSign(player.transform.position, isBuff);
            }

            StartCoroutine(ShrinkAndDestroy());
        }
    }

    private void ShowSpeedChangeSign(Vector3 position, bool isBuff)
    {
        if (speedChangeSignPrefab == null) return;

        Vector3 spawnPos = position + Vector3.up * 1.5f;
        GameObject signObj = Instantiate(speedChangeSignPrefab, spawnPos, Quaternion.identity);

        SpeedChangeSign signScript = signObj.GetComponent<SpeedChangeSign>();
        if (signScript != null)
        {
            signScript.Init(isBuff);
        }
    }

    private IEnumerator ShrinkAndDestroy()
    {
        isBeingEaten = true;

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
}