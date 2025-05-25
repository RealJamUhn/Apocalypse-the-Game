using UnityEngine;

public class Zombie : MonoBehaviour
{

    [SerializeField] private GameObject player;
    [SerializeField] private Animator zombie;

    private void Awake()
    {
        zombie = GetComponent<Animator>();
    }

    private void Update()
    {
        gameObject.transform.LookAt(player.transform);
        if (Vector3.Distance(gameObject.transform.position, player.transform.position) < 1)
        {
            zombie.SetTrigger("Attack");
        }
    }
    private void OnTriggerEnter(Collider collision)
    {
        if (collision.tag == "Bullet")
        {
            zombie.SetTrigger("Die");
            Invoke("ZombieDie", 2.5f);
        }
    }

    private void ZombieDie()
    {
        Destroy(gameObject);
    }
}
