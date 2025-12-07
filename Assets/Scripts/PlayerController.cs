using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f; // 속도를 조금 올렸습니다
    public float jumpForce = 1.5f; // 점프 높이 조절
    public float gravity = -25f; // 중력을 더 강하게 (낙하감 개선)

    [Header("Ground Check")]
    public Transform groundCheck; // 발바닥 위치 (빈 오브젝트)
    public float groundDistance = 0.4f; // 감지 반경
    public LayerMask groundMask; // 땅으로 인식할 레이어
    bool isGrounded;

    [Header("Camera System")]
    public Transform cameraContainer;
    public Transform firstPersonPos;
    public Transform thirdPersonPos;
    public KeyCode viewSwitchKey = KeyCode.V;
    public float mouseSensitivity = 2f;
    public float lookXLimit = 85f;

    private CharacterController characterController;
    private Vector3 velocity;
    private float rotationX = 0;
    private bool isFirstPerson = true;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        UpdateViewMode();
    }

    void Update()
    {
        // 1. 바닥 감지 (Physics.CheckSphere 사용)
        // groundCheck 위치에 보이지 않는 공을 만들어 groundMask에 닿는지 확인
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        // 땅에 있을 때 y 속도 초기화 (계속 떨어지는 가속도 방지)
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; // -2f 정도로 눌러줘야 접지가 잘 됩니다.
        }

        Move();
        Look();
        
        if (Input.GetKeyDown(viewSwitchKey))
        {
            isFirstPerson = !isFirstPerson;
            UpdateViewMode();
        }
    }

    void Move()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 moveDir = transform.right * moveX + transform.forward * moveZ;
        characterController.Move(moveDir * moveSpeed * Time.deltaTime);

        // 점프 로직
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            // 물리 공식: v = sqrt(h * -2 * g)
            velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
        }

        // 중력 적용
        velocity.y += gravity * Time.deltaTime;
        characterController.Move(velocity * Time.deltaTime);
    }

    // ... (Look, UpdateViewMode 함수는 이전과 동일)
    void Look()
    {
        rotationX += -Input.GetAxis("Mouse Y") * mouseSensitivity;
        rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);
        cameraContainer.localRotation = Quaternion.Euler(rotationX, 0, 0);
        transform.rotation *= Quaternion.Euler(0, Input.GetAxis("Mouse X") * mouseSensitivity, 0);
    }

    void UpdateViewMode()
    {
        if (isFirstPerson)
        {
            cameraContainer.position = firstPersonPos.position;
        }
        else
        {
            cameraContainer.position = thirdPersonPos.position;
            cameraContainer.LookAt(transform.position + Vector3.up * 1.5f);
        }
    }
}