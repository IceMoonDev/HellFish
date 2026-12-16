using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public GameObject MenuPrincipal; // à glisser depuis la Hierarchy

    public void CacherMenu()
    {
        MenuPrincipal.SetActive(false);
    }

    public void AfficherMenu()
    {
        MenuPrincipal.SetActive(true);
    }
}