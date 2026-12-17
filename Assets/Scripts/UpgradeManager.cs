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
    void Update()
    {
        bloodText.text = BloodBank.TotalBlood.ToString();
        worldlevel.text = Worldlevel.ToString();
    }
    //finupdate

    //recup stats
    [Header("Stats")]
   [SerializeField] public TMP_Text Speed;
   [SerializeField] public TMP_Text Swimforce;
   [SerializeField] public TMP_Text Damages;
   [SerializeField] public TMP_Text Boostcooldown;
   [SerializeField] public FishController2D fishController;
   [SerializeField] public PlayerEat fishdmg;

   void Stats()
    {
        Speed.text = fishController.maxSpeed.ToString();
        Swimforce.text = fishController.swimForce.ToString();
        Damages.text = fishdmg.attackDamage.ToString();
        Boostcooldown.text = fishController.boostCooldown.ToString();
    }

}