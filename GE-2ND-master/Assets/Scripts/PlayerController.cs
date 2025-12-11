using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 5f;      // 걷기 속도 (기존 moveSpeed 대체)
    public float sprintSpeed = 10f;   // 달리기 속도 (추가됨)
    public float jumpForce = 1.5f;
    public float gravity = -20f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;
    bool isGrounded;

    [Header("Camera System")]
    public Transform cameraContainer;
    public Transform firstPersonPos;
    public Transform thirdPersonPos;
    public KeyCode viewSwitchKey = KeyCode.V;
    public float mouseSensitivity = 2f;
    public float lookXLimit = 85f;

    private CharacterController characterController;
    private Vector3 velocity; // 중력(Y축) 계산용 벡터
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
        // 1. 바닥 감지
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        // 2. 이동 및 달리기 처리
        Move();

        // 3. 시선 처리
        Look();

        // 4. 시점 변환
        if (Input.GetKeyDown(viewSwitchKey))
        {
            isFirstPerson = !isFirstPerson;
            UpdateViewMode();
        }
    }

    void Move()
    {
        // 1. 입력 및 방향 계산
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 moveDir = transform.right * x + transform.forward * z;

        // 대각선 이동 속도 보정
        if (moveDir.magnitude > 1f) moveDir.Normalize();

        // 2. 달리기 속도 결정
        float currentSpeed = walkSpeed;
        if (Input.GetKey(KeyCode.LeftShift) && moveDir.magnitude > 0.1f)
        {
            currentSpeed = sprintSpeed;
        }

        // 3. 점프 및 중력 계산 (Y축)
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            // 점프 공식: v = sqrt(h * -2 * g)
            velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
        }

        // 중력 적용
        velocity.y += gravity * Time.deltaTime;

        // 4. 핵심 수정: 수평 이동과 수직 이동을 합쳐서 한 번에 적용
        // (방향 * 속도) + (위쪽 방향 * 수직 속도)
        Vector3 finalVelocity = (moveDir * currentSpeed) + (Vector3.up * velocity.y);

        // Move는 한 번만 호출!
        characterController.Move(finalVelocity * Time.deltaTime);
    }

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