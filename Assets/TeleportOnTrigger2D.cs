using UnityEngine;

public class TeleportOnTrigger2D : MonoBehaviour
{
    [Header("Target position")]
    public Vector2 teleportPosition = new Vector2(13f, -2f);

    [Header("Player tag")]
    public string playerTag = "Player";

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag)) return;

        // Si le joueur a un Rigidbody2D, on coupe la vitesse pour éviter les glissements
        Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
        }

        other.transform.position = teleportPosition;
    }
}
