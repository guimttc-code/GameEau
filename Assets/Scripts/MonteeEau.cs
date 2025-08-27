using UnityEngine;

public class WaterFill : MonoBehaviour
{
    public float fillSpeed = 0.1f; // vitesse de montée de l’eau
    public float maxHeight = 1.0f; // hauteur maximale de l’eau

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        if (transform.position.y < startPos.y + maxHeight)
        {
            transform.position += Vector3.up * fillSpeed * Time.deltaTime;
        }
    }
}
