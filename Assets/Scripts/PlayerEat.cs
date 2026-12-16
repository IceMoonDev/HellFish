using UnityEngine;
using TMPro;

public class PlayerEat : MonoBehaviour
{
    [Header("Références")]
    [SerializeField] private RunTimer runTimer;

    [Header("UI en jeu")]
    [SerializeField] private TMP_Text bloodText;

    public int RunBlood { get; private set; }

    private void Awake()
    {
        if (runTimer == null)
            runTimer = GetComponent<RunTimer>();
    }

    private void Start()
    {
        UpdateUI();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out EdibleFish fish) && fish.TryConsume(out int gainedBlood, out float gainedTime))
        {
            RunBlood += gainedBlood;
            UpdateUI();

            if (runTimer != null && gainedTime > 0f)
                runTimer.AddTime(gainedTime);
        }
    }

    private void UpdateUI()
    {
        if (bloodText != null)
            bloodText.text = RunBlood.ToString();
    }
}
