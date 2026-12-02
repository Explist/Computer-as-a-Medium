using UnityEngine;

public class Bullet : MonoBehaviour
{
    // components
    public Rigidbody2D rb;

    // values
    [SerializeField][Min(0f)] private float speed = 10f;
    [SerializeField][Min(0.1f)] private float destroyTime = 3f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb.linearVelocity = transform.up * speed;
        Destroy(gameObject, destroyTime);
    }
}
