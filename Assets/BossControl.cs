using UnityEngine;

public class BossControl : MonoBehaviour
{
    [SerializeField] private CharacterController control;
    [SerializeField] private float z;
    [SerializeField] private float x;

    private void OnTriggerEnter(Collider collision)
    {

    }
}
