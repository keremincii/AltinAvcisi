using UnityEngine;

// NPC: oyuncuyu görürse kovalar, görmezse durur
public class Enemy : MonoBehaviour
{
    public Transform player;
    public float speed = 3.5f;
    public float viewDistance = 12f;

    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0;
        direction.Normalize();

        if (CanSeePlayer(direction))
            rb.linearVelocity = direction * speed;
        else
            rb.linearVelocity = Vector3.zero;
    }

    // RAYCAST: ışın oyuncuya çarparsa görür, önce duvara çarparsa görmez
    bool CanSeePlayer(Vector3 direction)
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, direction, out hit, viewDistance,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))   // altınlar ışını kesmesin
            return hit.collider.CompareTag("Player");

        return false;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            FindAnyObjectByType<GameManager>().EndGame("KAYBETTİN! Düşman yakaladı");
    }
}
