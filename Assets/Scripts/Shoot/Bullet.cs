using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Bullet : MonoBehaviour
{
    public float speed = 20f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.linearVelocity = transform.forward * speed;
        GameManager.instance.UseBullet();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Target"))
        {
            collision.collider.GetComponent<Target>()?.Hit();
        }
        else if (collision.collider.CompareTag("Gate"))
        {
            collision.collider.GetComponent<BulletGate>()?.TriggerGate();
        }

        Destroy(gameObject);
    }
}
