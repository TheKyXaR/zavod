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
    private GameObject heldWheel;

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

        // Disable any scene camera so the generated first-person camera is the only active view.
        Camera[] sceneCameras = FindObjectsOfType<Camera>();
        foreach (Camera sceneCamera in sceneCameras)
        {
            if (sceneCamera.CompareTag("MainCamera"))
            {
                sceneCamera.enabled = false;
                AudioListener listener = sceneCamera.GetComponent<AudioListener>();
                if (listener != null)
                    listener.enabled = false;
            }
        }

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
        characterController.center = Vector3.zero;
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

        // Pick up a wheel from a pallet with the left mouse button.
        if (Cursor.lockState == CursorLockMode.Locked && Input.GetMouseButtonDown(0))
            TryPickUpWheel();

        // Install the held wheel at a machine with the right mouse button.
        if (Cursor.lockState == CursorLockMode.Locked && Input.GetMouseButtonDown(1))
            TryInstallWheel();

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

    private void TryPickUpWheel()
    {
        if (heldWheel != null || playerCamera == null)
            return;

        Ray ray = new Ray(playerCamera.position, playerCamera.forward);
        if (!Physics.Raycast(ray, out RaycastHit hit, 8f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            return;

        // Both black pallet objects carry this component.
        if (hit.collider.GetComponent<PrototypeBoxTargeting>() == null)
            return;

        GameObject wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        wheel.name = "Held Black Wheel";

        // Approximate passenger-car wheel dimensions: 68 cm diameter and 22 cm width.
        // Unity's cylinder axis is local Y; rotate it so the wheel is upright in the player's hands.
        wheel.transform.SetParent(playerCamera, false);
        wheel.transform.localPosition = new Vector3(0.42f, -0.32f, 0.75f);
        wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        wheel.transform.localScale = new Vector3(0.68f, 0.11f, 0.68f);

        Renderer wheelRenderer = wheel.GetComponent<Renderer>();
        if (wheelRenderer != null)
        {
            Material material = wheelRenderer.material;
            material.color = Color.black;
            if (material.HasProperty("_BaseColor"))
                material.SetColor("_BaseColor", Color.black);
            if (material.HasProperty("_Color"))
                material.SetColor("_Color", Color.black);
        }

        // The held object is visual only for now and must not collide with the player or scene.
        Collider wheelCollider = wheel.GetComponent<Collider>();
        if (wheelCollider != null)
            Destroy(wheelCollider);

        heldWheel = wheel;
        Debug.Log("Zavod: picked up a black wheel from a pallet.");
    }

    private void TryInstallWheel()
    {
        if (heldWheel == null || playerCamera == null)
            return;

        Ray ray = new Ray(playerCamera.position, playerCamera.forward);
        if (!Physics.Raycast(ray, out RaycastHit hit, 6f))
            return;

        PrototypeMachine machine = hit.collider.GetComponentInParent<PrototypeMachine>();
        if (machine == null || machine.IsWorking)
            return;

        machine.StartWork();
        Destroy(heldWheel);
        heldWheel = null;
        Debug.Log("Zavod: wheel installed. Machine work indicator activated.");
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
