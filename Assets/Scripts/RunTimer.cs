using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class RunTimer : MonoBehaviour
{
    [Header("Navigation")]
    [SerializeField] private string upgradeMenuSceneName = "NomDeTaSceneMenu";

    [Header("Réglages du Timer")]
    [SerializeField] private float startingTime = 30f;
    [SerializeField] private float maxTime = 60f;

    [Header("Références")]
    [SerializeField] private PlayerEat playerEat;

    [Header("UI en jeu")]
    [SerializeField] private TMP_Text timerText;

    [Header("UI Fin de manche")]
    [SerializeField] private GameObject endRunPanel;
    [SerializeField] private TMP_Text runBloodSummaryText;
    [SerializeField] private TMP_Text totalBloodSummaryText;

    private float currentTime;
    private bool isRunOver;

    private void Awake()
    {
        if (playerEat == null)
            playerEat = GetComponent<PlayerEat>();
    }

    private void Start()
    {
        Time.timeScale = 1f;
        currentTime = startingTime;
        isRunOver = false;

        if (endRunPanel != null)
            endRunPanel.SetActive(false);

        UpdateTimerUI();
    }

    private void Update()
    {
        if (isRunOver) return;

        currentTime -= Time.deltaTime;

        if (currentTime <= 0f)
        {
            currentTime = 0f;
            UpdateTimerUI();
            EndRun();
            return;
        }

        UpdateTimerUI();
    }

    public void AddTime(float seconds)
    {
        if (isRunOver) return;
        currentTime = Mathf.Min(currentTime + seconds, maxTime);
        UpdateTimerUI();
    }

    private void EndRun()
    {
        isRunOver = true;
        Time.timeScale = 0f;

        int earned = playerEat != null ? playerEat.RunBlood : 0;
        BloodBank.AddBlood(earned);

        if (endRunPanel != null)
            endRunPanel.SetActive(true);

        if (runBloodSummaryText != null)
            runBloodSummaryText.text = $"Gagné : +{earned}";

        if (totalBloodSummaryText != null)
            totalBloodSummaryText.text = $"Total en banque : {BloodBank.TotalBlood}";
    }

    private void UpdateTimerUI()
    {
        if (timerText == null) return;

        int minutes = Mathf.FloorToInt(currentTime / 60f);
        int seconds = Mathf.FloorToInt(currentTime % 60f);
        timerText.text = $"{minutes:00}:{seconds:00}";
    }

    // À relier au bouton "Rejouer" de ton écran de fin de manche
    public void LoadUpgradeMenu()
    {
        Time.timeScale = 1f; // Indispensable : EndRun() a mis le temps en pause à 0
        SceneManager.LoadScene(upgradeMenuSceneName);
    }

    // À relier au bouton "Rejouer" de ton écran de fin de manche
    public void RestartRun()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
