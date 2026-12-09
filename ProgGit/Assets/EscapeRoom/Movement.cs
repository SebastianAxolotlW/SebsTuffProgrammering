using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{

    [SerializeField] private InputActionReference controls;

    [SerializeField] private float speed;
    [SerializeField] private float smoothness;

    [SerializeField] private Rigidbody rb;
    [SerializeField] private Camera playerCam;

  private float CurrentSpeedX = 0f;
    private float CurrentSpeedY = 0f;

    void Start()
    {
        Debug.Log("Game Start");
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector2 input = controls.action.ReadValue<Vector2>();

        input *= speed;

        CurrentSpeedX = Mathf.Lerp(CurrentSpeedX, input.x, smoothness * Time.deltaTime);
        CurrentSpeedY = Mathf.Lerp(CurrentSpeedY, input.y, smoothness * Time.deltaTime);

        Vector3 movement = playerCam.transform.TransformDirection(new Vector3(input.x, 0, input.y));

        rb.linearVelocity = new Vector3(movement.x, rb.linearVelocity.y, movement.z);

    }
}
