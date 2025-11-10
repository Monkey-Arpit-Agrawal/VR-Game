using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

[RequireComponent(typeof(XRGrabInteractable))]
public class GunController : MonoBehaviour
{
    public Transform muzzle;
    public GameObject bulletPrefab;
    public float bulletSpeed = 25f;
    public AudioClip shootSfx;
    public ParticleSystem muzzleFlash;

    XRGrabInteractable grab;
    AudioSource audioSource;

    void Awake()
    {
        grab = GetComponent<XRGrabInteractable>();
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        grab.activated.AddListener(OnActivated);
    }

    void OnDestroy()
    {
        if (grab != null) grab.activated.RemoveListener(OnActivated);
    }

    private void OnActivated(ActivateEventArgs args)
    {
        Shoot();
    }

    void Shoot()
    {
        if (bulletPrefab == null || muzzle == null) return;
        GameObject b = Instantiate(bulletPrefab, muzzle.position, muzzle.rotation);
        Rigidbody rb = b.GetComponent<Rigidbody>();
        if (rb != null) rb.velocity = muzzle.forward * bulletSpeed;
        if (muzzleFlash != null) Instantiate(muzzleFlash, muzzle.position, muzzle.rotation);
        if (shootSfx != null) audioSource.PlayOneShot(shootSfx);
        Destroy(b, 5f);
    }
}
