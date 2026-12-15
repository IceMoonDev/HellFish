using UnityEngine;
using TMPro;

public class TexteDegats : MonoBehaviour
{
    public float vitesse = 1f;
    public float duree = 0.8f;

    public void Afficher(int montant)
    {
        GetComponent<TMP_Text>().text = montant.ToString();
        Destroy(gameObject, duree);
    }

    void Update()
    {
        transform.position += Vector3.up * vitesse * Time.deltaTime;
    }
}