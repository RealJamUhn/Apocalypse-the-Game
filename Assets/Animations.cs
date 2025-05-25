using UnityEngine;

public class Animations : MonoBehaviour
{

    [SerializeField] private Animator playerAnim;

    private void Awake()
    {
        playerAnim = GetComponent<Animator>();
    }

    private void Update()
    {
        if (Input.GetKey(KeyCode.W))
        {
            playerAnim.SetBool("Run", true);
        }
        else
        {
            playerAnim.SetBool("Run", false);
        }

        if (Input.GetKey(KeyCode.S))
        {
            playerAnim.SetBool("RunBack", true);
        }
        else
        {
            playerAnim.SetBool("RunBack", false);
        }

        if (Input.GetKey(KeyCode.A))
        {
            playerAnim.SetBool("RunLeft", true);
        }
        else
        {
            playerAnim.SetBool("RunLeft", false);
        }

        if (Input.GetKey(KeyCode.D))
        {
            playerAnim.SetBool("RunRight", true);
        }
        else
        {
            playerAnim.SetBool("RunRight", false);
        }
    }
}
