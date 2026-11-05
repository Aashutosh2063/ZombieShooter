using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShoot : MonoBehaviour
{
    [Header("References")]
    public GameObject bulletPrefab;
    public Transform barrelTip;

    [Header("Settings")]
    public float bulletSpeed = 40f;

    private AudioSource audioSource;
    private AudioClip shootSound;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        
        audioSource.playOnAwake = false;

        shootSound = Resources.Load<AudioClip>("gunSound");

        if (shootSound == null)
        {
            Debug.LogError("Could not find 'gunSound' in the Resources folder!");
        }
    }

    void Update()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            ShootInstance();
        }
        else if (Gamepad.current != null && Gamepad.current.rightTrigger.wasPressedThisFrame)
        {
            ShootInstance();
        }
    }

    void ShootInstance()
    {
        if (bulletPrefab == null || barrelTip == null) return;

        if (audioSource != null && shootSound != null)
        {
            audioSource.PlayOneShot(shootSound);
        }

        GameObject newBullet = Instantiate(bulletPrefab, barrelTip.position, barrelTip.rotation);

        Rigidbody rb = newBullet.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = barrelTip.forward * bulletSpeed;
        }

        Destroy(newBullet, 3f);
    }
}