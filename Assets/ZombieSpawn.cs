using UnityEngine;

public class ZombieSpawn : MonoBehaviour
{
    [SerializeField] private GameObject zombie;
    [SerializeField] private Transform spawn;
    private float cooldown;

    private void Update()
    {
        cooldown += Time.deltaTime;
        if (cooldown > 5)
        {
            cooldown = 0;
            Instantiate(zombie, spawn.position, spawn.rotation);
        }
    }
}
