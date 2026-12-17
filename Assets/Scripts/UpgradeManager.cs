using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Diagnostics;
using System;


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
        var fish = playerPrefab.GetComponentInChildren<FishController2D>();
        var miam = playerPrefab.GetComponentInChildren<PlayerEat>();

        bloodText.text = BloodBank.TotalBlood.ToString();
        worldlevel.text = Worldlevel.ToString();
        Speed.text = fish.maxSpeed.ToString();
        Swimforce.text = fish.swimForce.ToString();
        Damages.text = miam.attackDamage.ToString();
        Boostcooldown.text = fish.boostCooldown.ToString();
    }
    //finupdate

   


}