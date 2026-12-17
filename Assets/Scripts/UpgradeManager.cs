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

    //update des texte dans le menu
     [SerializeField] private TMP_Text bloodText;
     [SerializeField] private TMP_Text worldlevel;
     public float Worldlevel;
    void Update()
    {
        bloodText.text = BloodBank.TotalBlood.ToString();
        worldlevel.text = Worldlevel.ToString();
    }
    //finupdate
    
}