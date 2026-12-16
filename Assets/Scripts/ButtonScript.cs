using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public GameObject menuPrincipal;
    public GameObject menuOptions;

    // Appelée automatiquement par Unity au lancement de la scène
    void Start()
    {
        AfficherMenuPrincipal();
    }

    // Affiche le menu principal et cache tous les autres
    public void AfficherMenuPrincipal()
    {
        menuPrincipal.SetActive(true);
        menuOptions.SetActive(false);
    }

    public void OuvrirOptions()
    {
        menuPrincipal.SetActive(false);
        menuOptions.SetActive(true);
    }

    public void RetourMenu()
    {
        AfficherMenuPrincipal();
    }
}