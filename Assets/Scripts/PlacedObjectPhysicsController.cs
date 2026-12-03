using UnityEngine;

public class PlacedObjectPhysicsController : MonoBehaviour
{
    private Rigidbody rb;
    private bool physicsEnabled = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            // Start frozen in the air when placed
            rb.isKinematic = true;
            rb.useGravity = false;
        }
    }

    // Triggered when your projectile ball hits the object
    private void OnCollisionEnter(Collision collision)
    {
        if (!physicsEnabled && collision.gameObject.GetComponent<RaycastProjectileShooter>() != null || collision.rigidbody != null)
        {
            EnablePhysics();
        }
    }

    public void EnablePhysics()
    {
        physicsEnabled = true;
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
        }
    }

    public void TogglePhysics()
    {
        physicsEnabled = !physicsEnabled;
        if (rb != null)
        {
            rb.isKinematic = !physicsEnabled;
            rb.useGravity = physicsEnabled;
        }
    }
}