using UnityEngine;

public class SpeedChangeSign : MonoBehaviour
{
    private string text;
    private Color baseColor;
    private float lifetime = 1.5f;
    private float riseSpeed = 1f;
    private float timer;
    private GUIStyle style;
    private Camera cam;

    public static void Spawn(Vector3 position, bool isBuff, float fontSize = 30f)
    {
        GameObject go = new GameObject("SpeedChangeSign");
        go.transform.position = position;

        SpeedChangeSign sign = go.AddComponent<SpeedChangeSign>();
        sign.text = isBuff ? "+" : "\u2212";
        sign.baseColor = isBuff ? Color.green : Color.red;
        sign.cam = Camera.main != null ? Camera.main : FindAnyObjectByType<Camera>();
        sign.style = null;
        sign.fontSize = Mathf.RoundToInt(fontSize);
    }

    private int fontSize = 80;

    private void Update()
    {
        transform.position += Vector3.up * riseSpeed * Time.deltaTime;
        timer += Time.deltaTime;
        if (timer >= lifetime) Destroy(gameObject);
    }

    private void OnGUI()
    {
        if (cam == null) return;

        Vector3 screen = cam.WorldToScreenPoint(transform.position);
        if (screen.z < 0f) return; // derrière la caméra

        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label);
            style.fontSize = fontSize;
            style.fontStyle = FontStyle.Bold;
            style.alignment = TextAnchor.MiddleCenter;
        }

        Color c = baseColor;
        c.a = 1f - (timer / lifetime);
        style.normal.textColor = c;

        float size = fontSize * 1.5f;
        Rect rect = new Rect(screen.x - size / 2f, Screen.height - screen.y - size / 2f, size, size);
        GUI.Label(rect, text, style);
    }
}