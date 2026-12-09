using UnityEngine;
using UnityEngine.InputSystem;

public class DoorOpening : MonoBehaviour
{
    [SerializeField] private float DoorSpeed;
    private bool VaultOpen = false;
    private float Timer;
    void Update()
    {
        if (VaultOpen)
        {
            transform.Translate(Vector3.forward * DoorSpeed * Time.deltaTime);

            if (Time.time > Timer + 9f)
            {
                VaultOpen = false;
            }
        }
    }

    public void OpenDoor()
    {
        VaultOpen = true;
        Timer = Time.time;
    }
}
