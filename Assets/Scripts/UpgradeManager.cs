using UnityEngine;
using UnityEngine.SceneManagement;


public class UpgradeManager : MonoBehaviour
{
     public void PlayGame()
    {
        SceneManager.LoadSceneAsync("Game");
    }

    
}