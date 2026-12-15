using UnityEngine;

public class Cible : MonoBehaviour
{
    public int vieMax = 100;
    public int vie;
    public GameObject prefabTexteDegats;

    void Start()
    {
        vie = vieMax;
    }

    void OnEnable()  { ButtonScript.OnDegatsChanges += PrendreDegats; }
    void OnDisable() { ButtonScript.OnDegatsChanges -= PrendreDegats; }

    public void PrendreDegats(int montant)
    {
        vie -= montant;

        if (prefabTexteDegats != null)
        {
            Vector3 position = transform.position + Vector3.up * 0.5f;
            GameObject texte = Instantiate(prefabTexteDegats, position, Quaternion.identity);
            texte.GetComponent<TexteDegats>().Afficher(montant);
        }
    
        if (vie <= 0)
        {
            Destroy(gameObject);
        }
    }
}