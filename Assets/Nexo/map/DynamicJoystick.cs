using UnityEngine;
using UnityEngine.EventSystems;

public class DynamicJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [Header("Références UI")]
    public RectTransform joystickBg;
    public RectTransform joystickHandle;

    [Header("Réglages")]
    [Tooltip("Distance maximale du stick par rapport au centre")]
    public float handleRange = 80f;

    // Vecteur de direction à lire depuis votre script de joueur (entre -1 et 1)
    [HideInInspector] public Vector2 inputDirection = Vector2.zero;

    private RectTransform zoneRect;
    private Canvas canvas;

    void Start()
    {
        zoneRect = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        
        // Cache le joystick au démarrage
        joystickBg.gameObject.SetActive(false);
    }

    // Quand le doigt touche l'écran
    public void OnPointerDown(PointerEventData eventData)
    {
        joystickBg.gameObject.SetActive(true);
        
        // Place le fond du joystick exactement sous le doigt
        Vector2 localPoint;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(zoneRect, eventData.position, eventData.pressEventCamera, out localPoint))
        {
            joystickBg.anchoredPosition = localPoint;
        }

        OnDrag(eventData);
    }

    // Quand le doigt glisse sur l'écran
    public void OnDrag(PointerEventData eventData)
    {
        Vector2 position = Vector2.zero;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(joystickBg, eventData.position, eventData.pressEventCamera, out position))
        {
            // Normalise la position par rapport au rayon maximum
            inputDirection = position / handleRange;
            
            // Limite le vecteur à une longueur maximale de 1 (cercle)
            if (inputDirection.magnitude > 1.0f)
            {
                inputDirection = inputDirection.normalized;
            }

            // Déplace visuellement le stick central
            joystickHandle.anchoredPosition = inputDirection * handleRange;
        }
    }

    // Quand le doigt quitte l'écran
    public void OnPointerUp(PointerEventData eventData)
    {
        inputDirection = Vector2.zero;
        joystickHandle.anchoredPosition = Vector2.zero;
        
        // Cache à nouveau le joystick
        joystickBg.gameObject.SetActive(false);
    }
}
