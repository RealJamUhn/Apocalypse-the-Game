using UnityEngine;

public class Gun : MonoBehaviour
{
    [SerializeField] private Transform bulletSpawn;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float bulletSpeed = 10;
    [SerializeField] private float cooldown;
    [SerializeField] private Animator playerAnim;
    [SerializeField] private ParticleSystem muzzleFlash;

    private void Update()
    {
        if (Input.GetMouseButton(0) && cooldown > 0.25f)
        {
            muzzleFlash.Play();
            playerAnim.SetTrigger("FireIdle");
            playerAnim.SetTrigger("FireFwd");
            var bullet = Instantiate(bulletPrefab, bulletSpawn.position, bulletSpawn.rotation);
            bullet.GetComponent<Rigidbody>().linearVelocity = bulletSpawn.forward * bulletSpeed;
            cooldown = 0;
        }
        cooldown += Time.deltaTime;
    }
}