using UnityEngine;
using UnityEngine.SceneManagement;


public class MainMenu : MonoBehaviour
{
     public void PlayGame()
    {
        SceneManager.LoadSceneAsync("Ludo2_upgrading");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
