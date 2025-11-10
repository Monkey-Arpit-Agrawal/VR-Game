using UnityEngine;

public class Bullet : MonoBehaviour
{
    public int damage = 1;

    private void OnCollisionEnter(Collision collision)
    {
        Target t = collision.collider.GetComponent<Target>();
        if (t != null) t.Hit(damage);
        Destroy(gameObject);
    }
}
