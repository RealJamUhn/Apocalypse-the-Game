using UnityEngine;

public class BossControl : MonoBehaviour
{
    [SerializeField] private CharacterController control;
    [SerializeField] private float z;
    [SerializeField] private float x;

    void Update()
    {
        //x = Input.GetAxisRaw("Horizontal");
        //z = Input.GetAxisRaw("Vertical");
        //Vector3 move = transform.right * x * 5 * Time.deltaTime + transform.forward * z*5*Time.deltaTime;

        //control.Move(move);
    }
}
