using UnityEngine;

public class WinTrigger : MonoBehaviour
{
    public GameObject winText;       // Ton message de victoire
    public GameObject restartButton; // Ton bouton restart

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            winText.SetActive(true);       // Affiche le texte
            restartButton.SetActive(true); // Affiche le bouton
            Debug.Log("Player touché !");
        }
    }
}


