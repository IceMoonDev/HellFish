using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;



public class UpgradeManager : MonoBehaviour
{

    //boutton start
     public void PlayGame()
    {
        SceneManager.LoadSceneAsync("Game");
    }

    //update des texte dans la bar du haut
     [Header("Levels")]
     [SerializeField] private TMP_Text bloodText;
     [SerializeField] private TMP_Text worldlevel;
     public float Worldlevel;
         //recup stats
    [Header("Stats")]
   [SerializeField] public TMP_Text Speed;
   [SerializeField] public TMP_Text Swimforce;
   [SerializeField] public TMP_Text Damages;
   [SerializeField] public TMP_Text Boostcooldown;
    [SerializeField] private GameObject playerPrefab;
    public void UpgradeSpeed()    { UpgradeStats.SpeedBonus += 0.5f; }
    public void UpgradeDamage()   { UpgradeStats.DamageBonus += 2; }
   public void UpgradeBoost() { UpgradeStats.BoostCooldownReduction += 0.1f; }

    void Update()
    {
       bloodText.text = BloodBank.TotalBlood.ToString();
       worldlevel.text = Worldlevel.ToString();

      var fish = playerPrefab.GetComponentInChildren<FishController2D>();
        var playerEat = playerPrefab.GetComponentInChildren<PlayerEat>();

       Speed.text = (fish.maxSpeed + UpgradeStats.SpeedBonus).ToString("0.#");
       Damages.text = (playerEat.attackDamage + UpgradeStats.DamageBonus).ToString();
       Boostcooldown.text = Mathf.Max(0.2f, fish.boostCooldown - UpgradeStats.BoostCooldownReduction).ToString("0.0#");
       Swimforce.text = fish.swimForce.ToString();
    }
    //finupdate


}