using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{

    [SerializeField] private InputActionReference controls;

    [SerializeField] private float speed;
    [SerializeField] private float smoothness;

    private float CurrentSpeedX = 0f;
    private float CurrentSpeedY = 0f;

    void Start()
    {
        Debug.Log("Game Start");
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 input = controls.action.ReadValue<Vector2>();

        input *= speed * Time.deltaTime;

        CurrentSpeedX = Mathf.Lerp(CurrentSpeedX, input.x, smoothness * Time.deltaTime);
        CurrentSpeedY = Mathf.Lerp(CurrentSpeedY, input.y, smoothness * Time.deltaTime);

        transform.Translate(CurrentSpeedX, 0, CurrentSpeedY);

    }
}
