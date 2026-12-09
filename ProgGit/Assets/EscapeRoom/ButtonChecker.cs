using UnityEngine;
using UnityEngine.InputSystem;

public class ButtonChecker : MonoBehaviour
{
    [SerializeField] private InputActionReference controls;
    [SerializeField] private LayerMask mask;
    [SerializeField] private GameObject target_1;
    [SerializeField] private GameObject target_2;

    [SerializeField] private Transform CameraTransform;

    [SerializeField] private float DoorOpenSpeed;
    

    void Update()
    {
        bool input = controls.action.WasPressedThisFrame();
        if (input && Physics.Raycast(CameraTransform.position, CameraTransform.forward, out RaycastHit hit, 5f, mask))
        {
            if(hit.collider.gameObject.CompareTag("Button_1"))
            {
                Destroy(hit.collider.gameObject);
                target_1.GetComponent<MeshRenderer>().enabled = true;
                target_1.GetComponent<BoxCollider>().enabled = true;
            } else if (hit.collider.gameObject.CompareTag("Button_2"))
            {
                Destroy(hit.collider.gameObject);
                target_2.GetComponent<DoorOpening>().OpenDoor();
            }
            Debug.Log("Träff!");
        }
    }
}