using UnityEngine;
using UnityEngine.UI;

public class MyCam : MonoBehaviour
{

    [SerializeField] private float mouseX;
    [SerializeField] private float mouseY;
    [SerializeField] private Transform body;
    [SerializeField] private float zoomSpeed = 20f;
    [SerializeField] private float minFOV = 20f;
    [SerializeField] private float maxFOV = 60f;
    [SerializeField] private float smoothTime = 0.2f;
    [SerializeField] private float angleSmoothTime = 0.2f;
    [SerializeField] private float moveSmoothTime = 0.2f;
    [SerializeField] private float velocity = 0f;
    [SerializeField] private float rotationVelocity = 0f;
    [SerializeField] private float moveVelocity = 0f;
    private float prev;
    private float targetFOV;
    private float prevRotation;
    private float targetRotation;
    private float prevLoc;
    private float targetLoc;
    [SerializeField] private RawImage crosshair;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        prev = Camera.main.fieldOfView;
        prevRotation = Camera.main.transform.localEulerAngles.x;
        prevLoc = Camera.main.transform.position.y;
        crosshair.enabled = false;
    }

    private void Update()
    {
        mouseX = Input.GetAxis("Mouse X") * 100 * Time.deltaTime;
        body.Rotate(Vector3.up, mouseX);

        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if (scroll != 0f)
        {
            targetFOV -= scroll * zoomSpeed;
            targetFOV = Mathf.Clamp(targetFOV, minFOV, maxFOV);
            prev = targetFOV;
            targetRotation -= scroll * zoomSpeed / 5;
            targetRotation = Mathf.Clamp(targetRotation, 25f, 35f);
            prevRotation = targetRotation;
        }

        if (Input.GetMouseButton(1))
        {
            crosshair.enabled = true;
            targetFOV = 25;
            targetRotation = 8;
            targetLoc = 2.5f;

        }
        else
        {
            crosshair.enabled = false;
            targetFOV = prev;
            targetRotation = prevRotation;
            targetLoc = prevLoc;
        }

        Camera.main.fieldOfView = Mathf.SmoothDamp(Camera.main.fieldOfView, targetFOV, ref velocity, smoothTime);
        Camera.main.transform.localEulerAngles = new Vector3(Mathf.SmoothDamp(Camera.main.transform.localEulerAngles.x, targetRotation, ref rotationVelocity, angleSmoothTime), Camera.main.transform.localEulerAngles.y, Camera.main.transform.localEulerAngles.z);
        Camera.main.transform.position = new Vector3(Camera.main.transform.position.x, Mathf.SmoothDamp(Camera.main.transform.position.y, targetLoc, ref moveVelocity, moveSmoothTime), Camera.main.transform.position.z);
    }
}
