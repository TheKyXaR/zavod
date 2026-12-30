using UnityEngine;

/// <summary>
/// Creates a temporary first-person player for the Zavod prototype.
/// The player is generated automatically when a scene starts.
/// </summary>
public sealed class PrototypePlayer : MonoBehaviour
{
    private CharacterController controller;
    private Transform playerCamera;
    private float pitch;
    private float verticalVelocity;

    private const float WalkSpeed = 5f;
    private const float RunSpeed = 8f;
    private const float JumpHeight = 1.2f;
    private const float Gravity = -20f;
    private const float MouseSensitivity = 2f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void CreatePlayer()
    {
        // Avoid creating a second player if the scene is reloaded or already contains one.
        if (FindObjectOfType<PrototypePlayer>() != null)
            return;

        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.transform.position = new Vector3(0f, 1f, 0f);

        // CharacterController replaces the primitive's collider.
        CapsuleCollider capsuleCollider = player.GetComponent<CapsuleCollider>();
        if (capsuleCollider != null)
            Destroy(capsuleCollider);

        CharacterController characterController = player.AddComponent<CharacterController>();
        characterController.height = 2f;
        characterController.radius = 0.45f;
        characterController.center = new Vector3(0f, 1f, 0f);
        characterController.stepOffset = 0.3f;
        characterController.slopeLimit = 45f;

        PrototypePlayer movement = player.AddComponent<PrototypePlayer>();
        movement.controller = characterController;

        GameObject cameraObject = new GameObject("PlayerCamera");
        cameraObject.transform.SetParent(player.transform, false);
        cameraObject.transform.localPosition = new Vector3(0f, 1.6f, 0f);
        cameraObject.tag = "MainCamera";
        cameraObject.AddComponent<Camera>();
        cameraObject.AddComponent<AudioListener>();
        movement.playerCamera = cameraObject.transform;

        // Keep the capsule visible in the Scene view, but hide it from the first-person camera.
        Renderer renderer = player.GetComponent<Renderer>();
        if (renderer != null)
            renderer.enabled = false;

        Debug.Log("Zavod prototype player created. Controls: WASD, mouse, Shift, Space, Escape.");
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        Look();
        Move();

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            bool locked = Cursor.lockState == CursorLockMode.Locked;
            Cursor.lockState = locked ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = locked;
        }

        if (Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    private void Look()
    {
        if (Cursor.lockState != CursorLockMode.Locked)
            return;

        float mouseX = Input.GetAxis("Mouse X") * MouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * MouseSensitivity;

        transform.Rotate(Vector3.up * mouseX);
        pitch = Mathf.Clamp(pitch - mouseY, -85f, 85f);
        playerCamera.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    private void Move()
    {
        bool grounded = controller.isGrounded;
        if (grounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        Vector3 direction = (transform.right * horizontal + transform.forward * vertical).normalized;

        float speed = Input.GetKey(KeyCode.LeftShift) ? RunSpeed : WalkSpeed;
        Vector3 velocity = direction * speed;

        if (grounded && Input.GetKeyDown(KeyCode.Space))
            verticalVelocity = Mathf.Sqrt(JumpHeight * -2f * Gravity);

        verticalVelocity += Gravity * Time.deltaTime;
        velocity.y = verticalVelocity;

        controller.Move(velocity * Time.deltaTime);
    }
}
