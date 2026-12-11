using UnityEngine;
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float sprintSpeed = 10f;
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float mouseSensitivity = 3f;

    [SerializeField] private Transform fpsCamera;
    [SerializeField] private Transform thirdPersonCamera;

    [SerializeField] private Transform topDownCamera;

    [SerializeField] private float pushForce = 0.1f;

    [SerializeField] private float thirdPersonDistance = 3f;
    [SerializeField] private float thirdPersonHeight = 1.5f;
    [SerializeField] private GameObject topDownLight;

    [SerializeField] private Animator ani;


    private CharacterController controller;
    private float cameraPitch = 0f;
    private Vector3 velocity;
    private float defaultSpeed;
    private float gravity = -9.81f;
    private bool isGrounded;


    private bool isThirdPerson = false;
    private bool isTopDown = false;

    private bool isLightOn = true;

    private float thirdPersonYaw = 0f;
    private float thirdPersonPitch = 20f;

    private float topDownZoom = 10f;
    private readonly float zoom1 = 10f;
    private readonly float zoom2 = 7.5f;
    private readonly float zoom3 = 5f;



    void Start()
    {
        controller = GetComponent<CharacterController>();
        defaultSpeed = moveSpeed;
        Cursor.lockState = CursorLockMode.Locked;

        SwitchToFirstPerson();
    }

    void Update()
    {

        HandleCameraSwitch();
        HandleTopDownZoom();
        HandleTopDownLightLighting();

        if (isTopDown)
        {
            UpdateTopDownCamera();
            MouseLookFPS();
        }
        else if (isThirdPerson)
        {
            MouseLookThirdPerson();
        }
        else
        {
            MouseLookFPS();
        }

        movePlayer();
    }

    void HandleCameraSwitch()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            SwitchToFirstPerson();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            SwitchToThirdPerson();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            SwitchToTopDown();
        }
    }

    void SwitchToFirstPerson()
    {
        isThirdPerson = false;
        isTopDown = false;

        fpsCamera.gameObject.SetActive(true);
        thirdPersonCamera.gameObject.SetActive(false);
        topDownCamera.gameObject.SetActive(false);
    }

    void SwitchToThirdPerson()
    {
        isThirdPerson = true;
        isTopDown = false;

        fpsCamera.gameObject.SetActive(false);
        thirdPersonCamera.gameObject.SetActive(true);
        topDownCamera.gameObject.SetActive(false);

        thirdPersonYaw = transform.eulerAngles.y;
    }

    void SwitchToTopDown()
    {
        isThirdPerson = false;
        isTopDown = true;

        fpsCamera.gameObject.SetActive(false);
        thirdPersonCamera.gameObject.SetActive(false);
        topDownCamera.gameObject.SetActive(true);

        topDownZoom = zoom1;
    }

    void MouseLookFPS()
    {
        Vector2 mouseDelta = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));

        cameraPitch -= mouseDelta.y * mouseSensitivity;
        cameraPitch = Mathf.Clamp(cameraPitch, -90f, 90f);
        fpsCamera.localEulerAngles = Vector3.right * cameraPitch;

        transform.Rotate(Vector3.up * mouseDelta.x * mouseSensitivity);
    }


    void MouseLookThirdPerson()
    {
        Vector2 mouseDelta = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));

        thirdPersonYaw += mouseDelta.x * mouseSensitivity;
        thirdPersonPitch -= mouseDelta.y * mouseSensitivity;
        thirdPersonPitch = Mathf.Clamp(thirdPersonPitch, -10f, 60f);

        Quaternion rotation = Quaternion.Euler(thirdPersonPitch, thirdPersonYaw, 0);
        Vector3 offset = new Vector3(0, thirdPersonHeight, -thirdPersonDistance);

        thirdPersonCamera.position = transform.position + rotation * offset;
        thirdPersonCamera.LookAt(transform.position + Vector3.up * thirdPersonHeight);

        transform.rotation = Quaternion.Euler(0, thirdPersonYaw, 0);
    }


    void HandleTopDownZoom()
    {
        if (!isTopDown) return;

        if (Input.GetKeyDown(KeyCode.Alpha8))
        {
            topDownZoom = zoom1;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha9))
        {
            topDownZoom = zoom2;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha0))
        {
            topDownZoom = zoom3;
        }
    }

    void HandleTopDownLightLighting()
    {
        if (!isTopDown) return;

        if (Input.GetKeyDown(KeyCode.F) && !isLightOn)
        {
            topDownLight.SetActive(true);
            isLightOn = true;
        }
        else if (Input.GetKeyDown(KeyCode.F) && isLightOn)
        {
            topDownLight.SetActive(false);
            isLightOn = false;
        }

    }

    void UpdateTopDownCamera()
    {
        topDownCamera.position = new Vector3(transform.position.x, topDownZoom, transform.position.z);

        topDownCamera.rotation = Quaternion.Euler(90f, 0f, 0f);
    }


    void movePlayer()
    {
        isGrounded = controller.isGrounded;
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");



        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        Vector3 move = transform.right * horizontal + transform.forward * vertical;
        float moveMagnitude = move.magnitude;


        if (Input.GetKey(KeyCode.LeftShift) && moveMagnitude > 0)
        {
            moveSpeed = sprintSpeed;
            ani.SetFloat("speed", 3);
        }
        else if (moveMagnitude > 0)
        {
            moveSpeed = defaultSpeed;
            ani.SetFloat("speed", 1);
        }
        else
        {
            ani.SetFloat("speed", 0);
        }

        controller.Move(move * moveSpeed * Time.deltaTime);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
        }


        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.CompareTag("PushAble"))
        {
            Rigidbody rb = hit.collider.attachedRigidbody;
            if (rb != null && !rb.isKinematic)
            {
                Vector3 pushDirection = hit.point - transform.position;
                pushDirection.y = 0;
                pushDirection.Normalize();
                rb.AddForce(pushDirection * pushForce, ForceMode.Impulse);
            }
        }
    }


}
