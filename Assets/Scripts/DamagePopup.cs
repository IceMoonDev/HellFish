using UnityEngine;
using TMPro;

public class DamagePopup : MonoBehaviour
{
    [SerializeField] private float floatSpeed = 1.8f;
    [SerializeField] private float lifetime = 0.6f;

    private TMP_Text textMesh;
    private Color startColor;
    private float timer;

    private void Awake()
    {
        textMesh = GetComponent<TMP_Text>();
        if (textMesh != null)
            startColor = textMesh.color;
    }

    public void Setup(int damage)
    {
        if (textMesh != null)
            textMesh.text = $"-{damage}";

        // Petit décalage horizontal aléatoire pour éviter que les chiffres ne se superposent
        transform.position += new Vector3(Random.Range(-0.25f, 0.25f), 0.3f, 0f);
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        transform.position += Vector3.up * (floatSpeed * Time.deltaTime);

        if (textMesh != null)
        {
            timer += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, timer / lifetime);
            textMesh.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
        }
    }
}
