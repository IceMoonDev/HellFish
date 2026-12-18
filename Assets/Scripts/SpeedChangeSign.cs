using UnityEngine;
using TMPro;

public class SpeedChangeSign : MonoBehaviour
{
    [SerializeField] private TMP_Text label;
    [SerializeField] private float lifetime = 1.5f;
    [SerializeField] private float riseSpeed = 1f;

    private float timer;

    public void Init(bool isBuff)
    {
        if (label == null) label = GetComponentInChildren<TMP_Text>();

        label.text = isBuff ? "+ Vitesse" : "- Vitesse";
        label.color = isBuff ? Color.green : Color.red;
    }

    private void Update()
    {
        transform.position += Vector3.up * riseSpeed * Time.deltaTime;

        timer += Time.deltaTime;
        if (label != null)
        {
            Color c = label.color;
            c.a = 1f - (timer / lifetime);
            label.color = c;
        }

        if (timer >= lifetime) Destroy(gameObject);
    }
}
