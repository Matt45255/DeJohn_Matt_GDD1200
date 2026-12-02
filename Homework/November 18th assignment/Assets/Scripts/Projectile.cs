using UnityEngine;

public class Projectile : MonoBehaviour
{
    public Rigidbody projectile;
    public float speed = 4f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        projectile.linearVelocity = transform.forward * speed;
    }
}
