using UnityEngine;
using TMPro;

public class PlayerEat : MonoBehaviour
{
    [Header("Économie (Sang)")]
    [SerializeField] private int currentBlood = 0;

    [Header("UI")]
    [SerializeField] private TMP_Text bloodText;

    public int CurrentBlood => currentBlood;

    private void Start()
    {
        UpdateUI();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out EdibleFish fish))
        {
            int gained = fish.Consume();
            if (gained > 0)
            {
                AddBlood(gained);
            }
        }
    }

    public void AddBlood(int amount)
    {
        currentBlood += amount;
        UpdateUI();
    }

    public bool SpendBlood(int cost)
    {
        if (currentBlood < cost) return false;
        currentBlood -= cost;
        UpdateUI();
        return true;
    }

    private void UpdateUI()
    {
        if (bloodText != null)
            bloodText.text = currentBlood.ToString();
    }
}
