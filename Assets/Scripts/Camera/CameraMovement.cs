using UnityEngine;
using UnityEngine.InputSystem;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] public GameObject cameraObject;
    [SerializeField] public float movementSpeed = 1;
    [SerializeField] public float rotationSpeed = 1;
    [SerializeField] public float zoomSpeed = 1;


    [SerializeField] public Vector3 cameraPosition;
    [SerializeField] public Vector3 cameraRotation;
    [SerializeField] public float maxVerticalPosition = Mathf.Infinity;
    [SerializeField] public float minVerticalPosition = 0;
    [SerializeField] public float maxVerticalRotation = 90;
    [SerializeField] public float minVerticalRotation = -90;




    void Start()
    {
        cameraObject = gameObject;
        cameraPosition = gameObject.transform.position;
        cameraRotation = gameObject.transform.rotation.eulerAngles;
    }

    void Update()
    {
        //Position Input
        Vector3 keyboardInputPos = KeyboardMovementInput();
        Vector3 mouseInputPos = MouseMovementInput();

        //Normalize input
        Vector3 normalizedInputPos = Vector3.ClampMagnitude(keyboardInputPos + mouseInputPos, 1.0f);

        //Scroll
        Vector3 zoomMovement = Input.mouseScrollDelta.y * cameraObject.transform.forward;

        cameraPosition += (normalizedInputPos * movementSpeed * Time.deltaTime) + (zoomMovement * zoomSpeed * Time.deltaTime);
        cameraPosition.y = Mathf.Clamp(cameraPosition.y, minVerticalPosition, maxVerticalPosition);

        //Rotation
        Vector3 mouseInputRot = MouseRotationInput();

        cameraRotation += (mouseInputRot * rotationSpeed * Time.deltaTime);
        cameraRotation.x = Mathf.Clamp(cameraRotation.x, minVerticalRotation, maxVerticalRotation);


        //Set Position
        cameraObject.transform.position = cameraPosition;

        //Set Rotation
        cameraObject.transform.rotation = Quaternion.Euler(cameraRotation);
    }
    private Vector3 MouseMovementInput()
    {
        //Calculate forward direction of camera relative to world
        float yCamForwardRadian = (Mathf.PI * cameraObject.transform.rotation.eulerAngles.y) / 180;
        float yCamRightRadian = (Mathf.PI * (cameraObject.transform.rotation.eulerAngles.y + 90)) / 180;

        Vector3 cameraForward = new Vector3(Mathf.Sin(yCamForwardRadian), 0, Mathf.Cos(yCamForwardRadian));
        Vector3 cameraRight = new Vector3(Mathf.Sin(yCamRightRadian), 0, Mathf.Cos(yCamRightRadian));



        Vector3 mouseMovement = new Vector3(0,0,0);

        if (Input.GetMouseButton(1))
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;

            Vector3 forwardMovement = cameraForward * (-Input.GetAxisRaw("Mouse Y"));
            Vector3 rightMovement = cameraRight * (-Input.GetAxisRaw("Mouse X"));

            mouseMovement = forwardMovement + rightMovement;
        }
        else if (Input.GetMouseButtonUp(1))
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;

            mouseMovement = new Vector3(0, 0, 0);
        }

        return mouseMovement;
    }
    private Vector3 KeyboardMovementInput()
    {
        float yCamForwardRadian = (Mathf.PI * cameraObject.transform.rotation.eulerAngles.y) / 180;
        float yCamRightRadian = (Mathf.PI * (cameraObject.transform.rotation.eulerAngles.y + 90)) / 180;

        Vector3 cameraForward = new Vector3(Mathf.Sin(yCamForwardRadian), 0, Mathf.Cos(yCamForwardRadian));
        Vector3 cameraRight = new Vector3(Mathf.Sin(yCamRightRadian), 0, Mathf.Cos(yCamRightRadian));



        Vector3 forwardMovement = cameraForward * Input.GetAxis("Vertical");
        Vector3 rightMovement = cameraRight * Input.GetAxis("Horizontal");

        Vector3 verticalMovement = new Vector3(0, 0, 0);

        if(Input.GetKey(KeyCode.Q))
        {
            verticalMovement.y = -1;
        }
        else if(Input.GetKey(KeyCode.E))
        {
            verticalMovement.y = 1;
        }

        Vector3 keyboardMovement = forwardMovement + rightMovement + verticalMovement;

        return keyboardMovement;
    }
    private Vector3 MouseRotationInput()
    {
        Vector3 mouseRotation = new Vector3(0, 0, 0);

        if (Input.GetMouseButton(2))
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;

            mouseRotation = new Vector3(-Input.GetAxisRaw("Mouse Y"), Input.GetAxisRaw("Mouse X"), 0);
        }
        else if (Input.GetMouseButtonUp(2))
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;

            mouseRotation = new Vector3(0, 0, 0);
        }

        return mouseRotation;
    }
    //Add KeyboardRotationInput later
}