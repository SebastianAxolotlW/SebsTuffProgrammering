using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SocialPlatforms;

public class LookAround : MonoBehaviour
{

    [SerializeField] private Transform playerTransform;
    [SerializeField] private InputActionReference controls;
    [SerializeField] private float rotationspeed;
    [SerializeField] private float smoothness;


    Vector2 angles = new Vector2(0f, 0f);
    void Update()
    {


        Vector2 input = controls.action.ReadValue<Vector2>();

        input *= rotationspeed;

        angles.y += input.x;
        angles.x -= input.y;
        angles.x = Mathf.Clamp(angles.x, -20, 90);

        Vector3 cameraRotation = new Vector3(angles.x, angles.y);
        Vector3 playerRotation = new Vector3(0f, angles.y, 0f);

        transform.localRotation = Quaternion.Euler(cameraRotation);
        playerTransform.transform.rotation = Quaternion.Euler(playerRotation);

        Vector3 NewPositition = transform.position;

        transform.position = Vector3.Lerp(transform.position, playerTransform.position, smoothness * Time.deltaTime);

        Cursor.lockState = CursorLockMode.Locked;
    }
}
