using UnityEngine;
using static UnityEngine.GraphicsBuffer;

[RequireComponent(typeof(CharacterController))]
public class SimpleFPSController : MonoBehaviour
{
    [SerializeField] Animator Legs_Animator;
    [SerializeField] Animator Arms_Animator;

    [Header("Movement Settings")]
    public float walkSpeed = 5f;
    public float runSpeed = 10f;
    public float gravity = -9.81f;
    public float jumpHeight = 2f;

    // 在类中添加一个成员变量
    private float currentX = 0f;
    private float currentY = 0f;
    [SerializeField]private float smoothTime = 0.5f; // 调整这个值控制平滑程度

    [Header("Mouse Look Settings")]
    public float mouseSensitivity = 100f;
    public float maxLookAngle = 90f;
    public float minLookAngle = -90f;

    [Header("References")]
    public Transform playerCamera;

    private CharacterController controller;
    private Vector3 velocity;
    private float xRotation = 0f;
    private bool isGrounded;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        HandleMovement();
        HandleMouseLook();
    }

    private void HandleMovement()
    {
        // 地面检测
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        // 获取输入
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        currentX = Mathf.Lerp(currentX, x, Time.deltaTime / smoothTime);
        currentY = Mathf.Lerp(currentY, z, Time.deltaTime / smoothTime);
        Legs_Animator.SetFloat("MoveX", currentX);
        Legs_Animator.SetFloat("MoveY", currentY);


        // 计算移动方向
        Vector3 move = transform.right * x + transform.forward * z;

        // 判断是否在跑步
        float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;

        // 移动角色
        controller.Move(move * currentSpeed * Time.deltaTime);

        // 跳跃
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            Legs_Animator.CrossFade("Kick", 0.1f);
        }
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            Arms_Animator.SetInteger("OnWall",-1);
        }
        if (Input.GetKeyDown(KeyCode.CapsLock))
        {
            Arms_Animator.SetInteger("OnWall", 0);
        }

        float inspectorY = ConvertToInspectorRange(transform.localEulerAngles.y);
        float inspectorX = ConvertToInspectorRange(playerCamera.transform.localEulerAngles.x);
        Arms_Animator.SetFloat("RotateY", inspectorY);
        Arms_Animator.SetFloat("RotateX", inspectorX);

        // 应用重力
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
    float ConvertToInspectorRange(float angle)
    {
        angle = angle % 360;
        if (angle > 180)
            angle -= 360;
        else if (angle < -180)
            angle += 360;
        return angle;
    }
    private void HandleMouseLook()
    {
        // 获取鼠标输入
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // 垂直旋转（上下看）
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, minLookAngle, maxLookAngle);

        // 应用旋转
        playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }
}