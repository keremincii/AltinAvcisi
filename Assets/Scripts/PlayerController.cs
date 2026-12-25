using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 6f;

    Rigidbody rb;
    Vector3 direction;   // VECTOR3: oyuncunun hareket yönü

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");
        direction = new Vector3(x, 0, z).normalized;
    }

    // FIXEDUPDATE: Rigidbody fizikle hareket ettiği için burada
    void FixedUpdate()
    {
        Vector3 velocity = direction * speed;
        velocity.y = rb.linearVelocity.y;   // yerçekimi bozulmasın
        rb.linearVelocity = velocity;
    }
}
