using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Diagnostics;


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
    void Update()
    {
        bloodText.text = BloodBank.TotalBlood.ToString();
        worldlevel.text = Worldlevel.ToString();

        var fish = playerPrefab.GetComponentInChildren<FishController2D>();
        var playerEat = playerPrefab.GetComponentInChildren<PlayerEat>();

        Speed.text = fish.maxSpeed.ToString();
        Swimforce.text = fish.swimForce.ToString();
        Damages.text = playerEat.attackDamage.ToString();
        Boostcooldown.text = fish.boostCooldown.ToString();
    }
    //finupdate


}