using UnityEngine;
using System.Collections;

public class Trash : MonoBehaviour
{
    [SerializeField] private float speedChangeAmount = 2f;
    [SerializeField] private float effectDuration = 5f;
    [SerializeField] private float shrinkDuration = 0.5f;

    [SerializeField] private GameObject speedChangeSignPrefab; // assigner prefab dans l'inspecteur

    private bool isBeingEaten = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isBeingEaten) return;

        if (other.CompareTag("Player"))
        {
            FishController2D player = other.GetComponent<FishController2D>();
            if (player != null)
            {
                bool isBuff = Random.value > 0.5f;
                float effect = isBuff ? speedChangeAmount : -speedChangeAmount;
                player.ModifySpeed(effect, effectDuration);

                // Affiche le signe au-dessus du joueur
                ShowSpeedChangeSign(other.transform.position, isBuff);
            }

            StartCoroutine(ShrinkAndDestroy());
        }
    }

    private void ShowSpeedChangeSign(Vector3 position, bool isBuff)
    {
        if (speedChangeSignPrefab == null) return;

        // Positionner légèrement au-dessus du joueur
        Vector3 spawnPos = position + new Vector3(0, 1f, 0);

        // Instancier le texte (le canvas doit être en mode World Space ou gérer autrement)
        GameObject signObj = Instantiate(speedChangeSignPrefab, spawnPos, Quaternion.identity);

        // Si ton Canvas est en Screen Space Overlay, il faut convertir la position monde en écran
        // Sinon, mets le Canvas en World Space pour ce cas.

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
        Vector3 targetScale = Vector3.zero;

        float elapsed = 0f;

        while (elapsed < shrinkDuration)
        {
            transform.localScale = Vector3.Lerp(originalScale, targetScale, elapsed / shrinkDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localScale = targetScale;

        Destroy(gameObject);
    }
}
