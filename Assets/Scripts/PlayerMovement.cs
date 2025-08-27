using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;       // vitesse de déplacement
    public float jumpForce = 5f;   // force du saut
    private Rigidbody rb;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        // Déplacements (adaptés au clavier AZERTY : W A S D)
        float moveHorizontal = 0f;
        float moveVertical = 0f;

        if (Input.GetKey(KeyCode.W)) moveVertical = 1f;     // Avancer
        if (Input.GetKey(KeyCode.S)) moveVertical = -1f;    // Reculer
        if (Input.GetKey(KeyCode.A)) moveHorizontal = -1f;  // Gauche
        if (Input.GetKey(KeyCode.D)) moveHorizontal = 1f;   // Droite

        // Déplacement avec Rigidbody
        Vector3 movement = new Vector3(moveHorizontal, 0f, moveVertical).normalized;
        rb.MovePosition(transform.position + movement * speed * Time.fixedDeltaTime);
    }

    void Update()
    {
        // Saut (Espace)
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        // Vérifie si on touche une surface plate vers le haut
        foreach (ContactPoint contact in collision.contacts)
        {
            if (Vector3.Dot(contact.normal, Vector3.up) > 0.5f)
            {
                isGrounded = true;
            }
        }
    }
}
