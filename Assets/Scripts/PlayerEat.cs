using UnityEngine;
using TMPro;

public class PlayerEat : MonoBehaviour
{
    [Header("Attaque")]
    [SerializeField] public int attackDamage = 10;
    [SerializeField] private float attackCooldown = 0.4f;

    [Header("Références")]
    [SerializeField] private RunTimer runTimer;

    [Header("UI en jeu")]
    [SerializeField] private TMP_Text bloodText;

    public int RunBlood { get; private set; }
    private float nextAttackTime;

    private void Awake()
    {
        if (runTimer == null)
            runTimer = GetComponent<RunTimer>();
    }

    private void Start()
    {
        UpdateUI();
    }

    private void OnTriggerStay(Collider other)
    {
        Debug.Log("Contact 3D avec : " + other.name);

        if (Time.time < nextAttackTime) return;

        if (other.TryGetComponent(out EdibleFish fish))
        {
            Debug.Log("EdibleFish trouvé ! Dégâts : " + attackDamage);
            nextAttackTime = Time.time + attackCooldown;

            if (fish.TakeDamage(attackDamage, out int gainedBlood, out float gainedTime))
            {
                RunBlood += gainedBlood;
                UpdateUI();

                if (runTimer != null && gainedTime > 0f)
                    runTimer.AddTime(gainedTime);
            }
        }
    }


    private void UpdateUI()
    {
        if (bloodText != null)
            bloodText.text = RunBlood.ToString();
    }
}
