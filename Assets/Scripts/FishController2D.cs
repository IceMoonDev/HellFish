
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class FishController2D : MonoBehaviour
{
    [Header("Inputs")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference boostAction;

    [Header("Nage")]
    [SerializeField] public float swimForce = 20f;
    [SerializeField] public float maxSpeed = 7f;
    [SerializeField] private float rotationSpeed = 8f;
    [SerializeField] private float rotationOffset = 0f;

    [Header("Coup de nageoire (Boost)")]
    [SerializeField] private float boostImpulse = 8f;
    [SerializeField] public float boostCooldown = 1f;

    [Header("Visuel")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    private Rigidbody rb;
    private Vector2 moveInput;
    public bool boostQueued;
    private float nextBoostTime;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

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

        if (boostAction != null &&
            boostAction.action.WasPressedThisFrame())
        {
            Dash();
        }
    }

    // Fonction utilisable par le clavier et le bouton UI
    public void Dash()
    {
        if (!isActiveAndEnabled)
            return;

        if (Time.time >= nextBoostTime && !boostQueued)
        {
            boostQueued = true;
            nextBoostTime = Time.time + boostCooldown;
        }
    }

    private void FixedUpdate()
    {
        // Propulsion dans l'eau
        if (moveInput.sqrMagnitude > 0.01f)
        {
            Vector3 forceDir = new Vector3(
                moveInput.x, moveInput.y, 0f
            ).normalized;

            rb.AddForce(forceDir * swimForce, ForceMode.Force);

            // Rotation fluide
            float targetAngle = Mathf.Atan2(
                moveInput.y, moveInput.x
            ) * Mathf.Rad2Deg + rotationOffset;

            float smoothAngle = Mathf.LerpAngle(
                rb.rotation.eulerAngles.z,
                targetAngle,
                rotationSpeed * Time.fixedDeltaTime
            );

            rb.MoveRotation(
                Quaternion.Euler(0f, 0f, smoothAngle)
            );

            // Miroir du sprite
            if (spriteRenderer != null &&
                Mathf.Abs(moveInput.x) > 0.05f)
            {
                spriteRenderer.flipY = moveInput.x < 0f;
            }
        }

        // Impulsion du Dash
        if (boostQueued)
        {
            Vector3 boostDir = moveInput.sqrMagnitude > 0.01f
                ? new Vector3(
                    moveInput.x, moveInput.y, 0f
                  ).normalized
                : new Vector3(
                    transform.right.x, transform.right.y, 0f
                  ).normalized;

            rb.AddForce(
                boostDir * boostImpulse,
                ForceMode.Impulse
            );

            boostQueued = false;
        }

        // Limitation de la vitesse
        if (rb.linearVelocity.magnitude > maxSpeed &&
            Time.time > nextBoostTime - boostCooldown + 0.25f)
        {
            rb.linearVelocity = Vector3.Lerp(
                rb.linearVelocity,
                rb.linearVelocity.normalized * maxSpeed,
                5f * Time.fixedDeltaTime
            );
        }
    }
}
