using UnityEngine;
using UnityEngine.SceneManagement; // Pour recharger la scène

public class PlayerDrowning : MonoBehaviour
{
    public Transform water;           // Référence à l’eau
    public float drownDelay = 2f;     // Temps sous l’eau avant la noyade
    public GameObject deathUI;        // Référence vers ton Panel UI de mort

    private float timer = 0f;
    private bool isDead = false;

    void Start()
    {
        if (deathUI != null)
            deathUI.SetActive(false); // Cache l'UI au démarrage
    }

    void Update()
    {
        if (isDead) return;

        // Vérifie si le joueur est sous l’eau
        if (water.position.y > transform.position.y)
        {
            timer += Time.deltaTime;

            if (timer >= drownDelay)
            {
                Die();
            }
        }
        else
        {
            timer = 0f;
        }
    }

    void Die()
    {
        isDead = true;
        Debug.Log("💀 Le joueur est noyé !");

        // Désactive le rendu du joueur (disparaît)
        Renderer[] rends = GetComponentsInChildren<Renderer>();
        foreach (Renderer r in rends) r.enabled = false;



        // Affiche l’UI de mort
        if (deathUI != null)
            deathUI.SetActive(true);

        Time.timeScale = 0f; // met le temps du jeu en pause

    }

    // 👉 Fonction appelée par le bouton Restart
    public void RestartScene()
    {
        Time.timeScale = 1f; // remet le temps à la normale
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

}
