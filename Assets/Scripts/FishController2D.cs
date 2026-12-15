using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class FishController2D : MonoBehaviour
{
    [Header("Inputs")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference boostAction;

    [Header("Nage")]
    [SerializeField] private float swimForce = 20f;
    [SerializeField] private float maxSpeed = 7f;
    [SerializeField] private float rotationSpeed = 8f;
    [SerializeField] private float rotationOffset = -90f;

    [Header("Coup de nageoire (Boost)")]
    [SerializeField] private float boostImpulse = 8f;
    [SerializeField] private float boostCooldown = 1f;

    [Header("Visuel")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private bool boostQueued;
    private float nextBoostTime;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void OnEnable()
    {
        moveAction?.action.Enable();
        boostAction?.action.Enable();
    }

    private void OnDisable()
    {
        moveAction?.action.Disable();
        boostAction?.action.Disable();
    }

    private void Update()
    {
        if (moveAction != null)
            moveInput = moveAction.action.ReadValue<Vector2>();

        if (boostAction != null && boostAction.action.WasPressedThisFrame() && Time.time >= nextBoostTime)
        {
            boostQueued = true;
            nextBoostTime = Time.time + boostCooldown;
        }
    }

    private void FixedUpdate()
    {
        // 1. Propulsion dans l'eau
        if (moveInput.sqrMagnitude > 0.01f)
        {
            rb.AddForce(moveInput.normalized * swimForce, ForceMode2D.Force);

            // 2. Rotation fluide vers la direction de nage
            float targetAngle = Mathf.Atan2(moveInput.y, moveInput.x) * Mathf.Rad2Deg + rotationOffset;
            float smoothAngle = Mathf.LerpAngle(rb.rotation, targetAngle, rotationSpeed * Time.fixedDeltaTime);
            rb.MoveRotation(smoothAngle);

            // 3. Retourner le sprite verticalement quand il nage à gauche (évite qu'il soit sur le dos)
            if (spriteRenderer != null && Mathf.Abs(moveInput.x) > 0.05f)
                spriteRenderer.flipY = moveInput.x < 0f;
        }

        // 4. Coup de nageoire (impulsion)
        if (boostQueued)
        {
            Vector2 boostDir = moveInput.sqrMagnitude > 0.01f ? moveInput.normalized : (Vector2)transform.right;
            rb.AddForce(boostDir * boostImpulse, ForceMode2D.Impulse);
            boostQueued = false;
        }

        // 5. Plafonner la vitesse de croisière (en laissant le boost dépasser brièvement)
        // Remplace rb.linearVelocity par rb.velocity si tu es sous Unity 2022 ou antérieur
        if (rb.linearVelocity.magnitude > maxSpeed && Time.time > nextBoostTime - boostCooldown + 0.25f)
        {
            rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, rb.linearVelocity.normalized * maxSpeed, 5f * Time.fixedDeltaTime);
        }
    }
}
