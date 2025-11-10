using UnityEngine;

public class Target : MonoBehaviour
{
    public int points = 1;
    public GameObject destroyFX;
    public AudioClip hitSfx;

    public void Hit(int dmg)
    {
        ScoreManager.Instance.AddScore(points);
        if (destroyFX != null) Instantiate(destroyFX, transform.position, Quaternion.identity);
        if (hitSfx != null) AudioSource.PlayClipAtPoint(hitSfx, transform.position);
        gameObject.SetActive(false);
    }
}
