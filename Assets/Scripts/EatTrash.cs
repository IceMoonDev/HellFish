using UnityEngine;
using System.Collections;

public class Trash : MonoBehaviour
{
    [SerializeField] private float speedChangeAmount = 2f;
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
                bool isBuff = Random.value > 0.5f;
                float effect = isBuff ? speedChangeAmount : -speedChangeAmount;
                TemporarySpeedEffect.Apply(player, effect, effectDuration);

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