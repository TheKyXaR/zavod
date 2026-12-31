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
    private GameObject heldOilFunnel;
    private bool heldWheelProcessed;
    private bool heldWheelDefective;
    private int heldWheelMachineAttempts;
    private string heldWheelType = "212";
    private string heldWheelKokile = "К1";
    private float heldWheelFlipAmount;
    private bool isPaused;
    private PrototypeMachineStartButton heldStartButton;
    private float machineStartHoldTime;
    private const float MachineStartHoldDuration = 3f;
    private static Texture2D holdRingTexture;

    private const float WalkSpeed = 5f;
    private const float RunSpeed = 8f;
    private const float JumpHeight = 1.2f;
    private const float Gravity = -20f;
    private const float MouseSensitivity = 2f;
    private const float WheelThickness = 0.22f;
    private const float WheelFlipSpeed = 720f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void CreatePlayer()
    {
        if (FindFirstObjectByType<PrototypePlayer>() != null)
            return;

        Camera[] sceneCameras = FindObjectsByType<Camera>(FindObjectsSortMode.None);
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
        if (MachineNoteBoard.IsWindowOpen || PrototypeMachineSettingsBoard.IsWindowOpen)
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SetPaused(!isPaused);
            return;
        }

        if (isPaused)
            return;

        if (heldWheel != null)
            UpdateHeldWheelFlip();

        Look();
        Move();

        if (Cursor.lockState == CursorLockMode.Locked)
        {
            HandleLeftMouse();
            HandleRightMouse();
        }
    }

    private void UpdateHeldWheelFlip()
    {
        float target = Input.GetKey(KeyCode.R) ? 180f : 0f;
        heldWheelFlipAmount = Mathf.MoveTowards(
            heldWheelFlipAmount, target, WheelFlipSpeed * Time.deltaTime);

        Quaternion baseRotation = Quaternion.Euler(0f, 0f, 90f);
        heldWheel.transform.localRotation = baseRotation *
            Quaternion.Euler(heldWheelFlipAmount, 0f, 0f);
    }

    private void SetPaused(bool paused)
    {
        isPaused = paused;
        Time.timeScale = isPaused ? 0f : 1f;
        Cursor.lockState = isPaused ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isPaused;
    }

    private void OnGUI()
    {
        if (heldStartButton != null && machineStartHoldTime > 0f)
        {
            EnsureHoldRingTexture();
            float progress = Mathf.Clamp01(machineStartHoldTime / MachineStartHoldDuration);
            UpdateHoldRingTexture(progress);
            const float ringSize = 76f;
            GUI.DrawTexture(new Rect((Screen.width - ringSize) * 0.5f,
                (Screen.height - ringSize) * 0.5f, ringSize, ringSize), holdRingTexture);
        }

        if (!isPaused)
            return;

        const float panelWidth = 440f;
        const float panelHeight = 190f;
        Rect panel = new Rect(
            (Screen.width - panelWidth) * 0.5f,
            (Screen.height - panelHeight) * 0.5f,
            panelWidth,
            panelHeight);

        GUI.Box(panel, "Пауза — налаштування тесту");

        float greenChance = PrototypeRollerWheel.GreenChancePercent;
        GUI.Label(new Rect(panel.x + 24f, panel.y + 48f, panelWidth - 48f, 24f),
            "Шанс зеленого результату: " + Mathf.RoundToInt(greenChance) + "%");

        greenChance = GUI.HorizontalSlider(
            new Rect(panel.x + 24f, panel.y + 82f, panelWidth - 48f, 24f),
            greenChance, 0f, 100f);
        PrototypeRollerWheel.GreenChancePercent = greenChance;

        GUI.Label(new Rect(panel.x + 24f, panel.y + 112f, panelWidth - 48f, 24f),
            "Жовтий результат: " + (100 - Mathf.RoundToInt(greenChance)) + "%");

        if (GUI.Button(new Rect(panel.x + 145f, panel.y + 145f, 150f, 30f), "Продовжити"))
            SetPaused(false);
    }

    private void HandleRightMouse()
    {
        if (!Input.GetMouseButtonDown(1) || playerCamera == null)
            return;

        Ray ray = new Ray(playerCamera.position, playerCamera.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, 8f,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            PrototypeChipBin bin = hit.collider.GetComponentInParent<PrototypeChipBin>();
            if (bin != null)
            {
                bin.Clear();
                Debug.Log("Zavod: metal chip bin emptied.");
            }
        }
    }

    private void HandleLeftMouse()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray startRay = new Ray(playerCamera.position, playerCamera.forward);
            if (Physics.Raycast(startRay, out RaycastHit startHit, 8f,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                PrototypeMachineStartButton startButton =
                    startHit.collider.GetComponentInParent<PrototypeMachineStartButton>();
                if (startButton != null && startButton.Machine != null &&
                    startButton.Machine.HasWheel && !startButton.Machine.IsWorking &&
                    !startButton.Machine.IsComplete)
                {
                    heldStartButton = startButton;
                    machineStartHoldTime = 0f;
                    startButton.Machine.BeginStartHold();
                    return;
                }
            }
            TryInteract();
        }

        if (heldStartButton == null) return;

        if (!Input.GetMouseButton(0))
        {
            heldStartButton.Machine.CancelStartHold();
            heldStartButton = null;
            machineStartHoldTime = 0f;
            return;
        }

        Ray ray = new Ray(playerCamera.position, playerCamera.forward);
        bool stillLookingAtButton =
            Physics.Raycast(ray, out RaycastHit hit, 8f, Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore) &&
            hit.collider.GetComponentInParent<PrototypeMachineStartButton>() == heldStartButton;

        if (!stillLookingAtButton)
        {
            heldStartButton.Machine.CancelStartHold();
            heldStartButton = null;
            machineStartHoldTime = 0f;
            return;
        }

        machineStartHoldTime += Time.deltaTime;
        if (machineStartHoldTime >= MachineStartHoldDuration)
        {
            heldStartButton.Machine.StartLoadedWork();
            heldStartButton = null;
            machineStartHoldTime = 0f;
        }
    }

    private void TryInteract()
    {
        if (playerCamera == null)
            return;

        Ray ray = new Ray(playerCamera.position, playerCamera.forward);
        if (!Physics.Raycast(ray, out RaycastHit hit, 8f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            return;

        PrototypeOilTank oilTank = hit.collider.GetComponentInParent<PrototypeOilTank>();
        PrototypeOilFunnel funnel = hit.collider.GetComponentInParent<PrototypeOilFunnel>();

        if (heldOilFunnel != null)
        {
            if (oilTank != null && oilTank.Refill())
            {
                Destroy(heldOilFunnel);
                heldOilFunnel = null;
                Debug.Log("Zavod: machine oil tank refilled.");
            }
            return;
        }

        if (heldWheel == null && funnel != null)
        {
            heldOilFunnel = funnel.gameObject;
            Destroy(funnel);
            heldOilFunnel.transform.SetParent(playerCamera, false);
            heldOilFunnel.transform.localPosition = new Vector3(0.38f, -0.28f, 0.62f);
            heldOilFunnel.transform.localRotation = Quaternion.Euler(0f, 0f, 20f);
            return;
        }

        PrototypeMachineSettingsBoard settingsBoard = hit.collider.GetComponentInParent<PrototypeMachineSettingsBoard>();
        if (settingsBoard != null)
        {
            settingsBoard.Open();
            return;
        }

        MachineNoteBoard noteBoard = hit.collider.GetComponentInParent<MachineNoteBoard>();
        if (noteBoard != null)
        {
            noteBoard.Open();
            return;
        }

        PrototypeBoxTargeting pallet = hit.collider.GetComponent<PrototypeBoxTargeting>();
        PrototypeMachineStartButton startButton = hit.collider.GetComponentInParent<PrototypeMachineStartButton>();
        if (startButton != null)
            return;

        PrototypeRollerWheel rollerWheel = hit.collider.GetComponentInParent<PrototypeRollerWheel>();
        PrototypeLooseWheel looseWheel = hit.collider.GetComponentInParent<PrototypeLooseWheel>();
        bool hitRollers = hit.collider.gameObject.name == "Grey Exit Block";
        bool hitDefectPlate = hit.collider.gameObject.name == "Red Defect Scrap Plate";
        bool hitFloor = hit.collider.gameObject.name == "Plane" && hit.normal.y > 0.5f;

        if (heldWheel == null)
        {
            if (looseWheel != null)
                PickUpLooseWheel(looseWheel);
            else if (rollerWheel != null && rollerWheel.CanBePickedUp)
                PickUpYellowWheel(rollerWheel);
            else if (pallet != null)
            {
                PrototypePalletInventory inventory = pallet.GetComponent<PrototypePalletInventory>();
                if (inventory != null && inventory.TryTakeWheel(out string wheelType, out string kokile))
                    CreateHeldWheel(false, wheelType, kokile);
            }
            PrototypeMachineSpindle completedSpindleTarget =
                hit.collider.GetComponentInParent<PrototypeMachineSpindle>();
            if (completedSpindleTarget != null && completedSpindleTarget.Machine != null &&
                completedSpindleTarget.Machine.HasWheel &&
                !completedSpindleTarget.Machine.IsWorking &&
                !completedSpindleTarget.Machine.IsComplete &&
                completedSpindleTarget.Machine.IsDoorOpen)
            {
                PrototypeMachine loadedMachine = completedSpindleTarget.Machine;
                if (loadedMachine.TakeLoadedWheel(out int attempts, out string loadedType,
                    out string loadedKokile, out bool loadedDefective, out bool loadedProcessed))
                {
                    heldWheel = loadedMachine.DetachMountedWheelVisual();
                    if (heldWheel != null)
                    {
                        heldWheel.transform.SetParent(playerCamera, false);
                        heldWheel.transform.localPosition = new Vector3(0.42f, -0.32f, 0.75f);
                        heldWheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                        heldWheelProcessed = loadedProcessed;
                        heldWheelDefective = loadedDefective;
                        heldWheelMachineAttempts = attempts;
                        heldWheelType = loadedType;
                        heldWheelKokile = loadedKokile;
                        Debug.Log("Zavod: wheel removed from machine before starting.");
                    }
                }
            }
            else if (completedSpindleTarget != null && completedSpindleTarget.Machine != null &&
                completedSpindleTarget.Machine.IsComplete)
            {
                PrototypeMachine completedMachine = completedSpindleTarget.Machine;
                bool defective = completedMachine.IsDefective;
                int attempts = completedMachine.MachineAttempts;
                string wheelType = completedMachine.WheelType;
                string kokile = completedMachine.Kokile;
                completedMachine.TakeProcessedWheel();
                CreateHeldWheel(true, wheelType, kokile);
                heldWheelMachineAttempts = attempts;
                heldWheelDefective = defective;
                if (defective)
                    SetObjectColor(heldWheel.transform.Find("Black Wheel Body").gameObject, Color.red);
                Debug.Log(defective
                    ? "Zavod: defective wheel taken from the spindle."
                    : "Zavod: processed wheel taken from the spindle.");
            }

            return;
        }

        if (looseWheel != null && hit.normal.y > 0.35f &&
            heldWheelDefective == looseWheel.IsDefective)
        {
            PlaceWheelOnWheel(hit, looseWheel);
            return;
        }

        if (hitFloor)
        {
            PlaceWheelOnFloor(hit);
            return;
        }

        if (heldWheelDefective && hitDefectPlate && hit.normal.y > 0.5f)
        {
            PlaceDefectiveWheelOnPlate(hit);
            return;
        }

        if (heldWheelProcessed && !heldWheelDefective && hitRollers && hit.normal.y > 0.5f)
        {
            PlaceProcessedWheelOnRollers(hit);
            return;
        }

        PrototypeMachineSpindle spindleTarget = hit.collider.GetComponentInParent<PrototypeMachineSpindle>();
        if (spindleTarget != null && spindleTarget.Machine != null &&
            spindleTarget.Machine.CanAcceptWheel)
        {
            PrototypeMachine targetMachine = spindleTarget.Machine;
            heldWheelMachineAttempts++;
            bool loaded = targetMachine.LoadWheel(
                heldWheelMachineAttempts, heldWheelType, heldWheelKokile, heldWheelDefective, heldWheelProcessed);
            if (!loaded) return;

            GameObject mountedVisual = heldWheel;
            // Do not parent the wheel to the spindle: its platform has a 0.1 Y scale,
            // which would squash the wheel. Keep it in world space at the platform height.
            mountedVisual.transform.SetParent(null, true);
            mountedVisual.transform.position = spindleTarget.transform.position +
                Vector3.up * 0.21f;
            mountedVisual.transform.rotation = Quaternion.identity;
            targetMachine.SetMountedWheelVisual(mountedVisual);

            heldWheel = null;
            heldWheelProcessed = false;
            heldWheelDefective = false;
            Debug.Log("Zavod: wheel " + heldWheelType + " / " + heldWheelKokile +
                " mounted on spindle. Hold the start button for 3 seconds.");
            heldWheelType = "212";
            heldWheelKokile = "К1";
            heldWheelFlipAmount = 0f;
            return;
        }
    }

    private void PlaceWheelOnFloor(RaycastHit hit)
    {
        if (heldWheel == null)
            return;

        GameObject placedWheel = heldWheel;
        placedWheel.transform.SetParent(null, true);
        placedWheel.transform.position = new Vector3(
            hit.point.x,
            hit.collider.bounds.max.y + WheelThickness * 0.5f,
            hit.point.z);
        placedWheel.transform.rotation = Quaternion.identity;

        BoxCollider wheelCollider = placedWheel.AddComponent<BoxCollider>();
        wheelCollider.size = new Vector3(1.36f, WheelThickness, 1.36f);

        PrototypeLooseWheel looseWheel = placedWheel.AddComponent<PrototypeLooseWheel>();
        looseWheel.Initialize(heldWheelProcessed, heldWheelDefective, heldWheelMachineAttempts, heldWheelType, heldWheelKokile);

        heldWheel = null;
        heldWheelProcessed = false;
        heldWheelDefective = false;
        heldWheelFlipAmount = 0f;
        Debug.Log("Zavod: wheel placed on the floor workspace.");
    }

    private void PlaceWheelOnWheel(RaycastHit hit, PrototypeLooseWheel supportingWheel)
    {
        if (heldWheel == null || supportingWheel == null)
            return;

        GameObject placedWheel = heldWheel;
        placedWheel.transform.SetParent(null, true);
        placedWheel.transform.position = new Vector3(
            hit.point.x,
            supportingWheel.GetComponent<Collider>().bounds.max.y + WheelThickness * 0.5f,
            hit.point.z);
        placedWheel.transform.rotation = Quaternion.identity;

        BoxCollider wheelCollider = placedWheel.AddComponent<BoxCollider>();
        wheelCollider.size = new Vector3(1.36f, WheelThickness, 1.36f);

        PrototypeLooseWheel loose = placedWheel.AddComponent<PrototypeLooseWheel>();
        loose.Initialize(heldWheelProcessed, heldWheelDefective, heldWheelMachineAttempts, heldWheelType, heldWheelKokile);

        heldWheel = null;
        heldWheelProcessed = false;
        heldWheelDefective = false;
        heldWheelFlipAmount = 0f;
        Debug.Log("Zavod: wheel stacked on another wheel.");
    }

    private void PickUpLooseWheel(PrototypeLooseWheel looseWheel)
    {
        if (looseWheel == null || playerCamera == null)
            return;

        bool processed = looseWheel.IsProcessed;
        bool defective = looseWheel.IsDefective;
        int attempts = looseWheel.MachineAttempts;
        string wheelType = looseWheel.WheelType;
        string kokile = looseWheel.Kokile;
        GameObject wheelObject = looseWheel.gameObject;
        looseWheel.PickUp(
            playerCamera,
            new Vector3(0.42f, -0.32f, 0.75f),
            Quaternion.Euler(0f, 0f, 90f));

        heldWheel = wheelObject;
        heldWheelProcessed = processed;
        heldWheelDefective = defective;
        heldWheelMachineAttempts = attempts;
        heldWheelType = wheelType;
        heldWheelKokile = kokile;
        heldWheelFlipAmount = 0f;
    }

    private void PlaceProcessedWheelOnRollers(RaycastHit hit)
    {
        if (heldWheel == null)
            return;

        GameObject placedWheel = heldWheel;
        placedWheel.transform.SetParent(null, true);
        placedWheel.transform.position = new Vector3(
            hit.point.x,
            hit.collider.bounds.max.y + WheelThickness * 0.5f,
            hit.point.z);
        placedWheel.transform.rotation = Quaternion.identity;

        Renderer wheelBody = placedWheel.transform.Find("Black Wheel Body")?.GetComponent<Renderer>();
        BoxCollider wheelCollider = placedWheel.AddComponent<BoxCollider>();
        wheelCollider.size = new Vector3(1.36f, WheelThickness, 1.36f);
        PrototypeRollerWheel rollerWheel = placedWheel.AddComponent<PrototypeRollerWheel>();
        rollerWheel.BeginProcessing(hit.collider.bounds, transform, wheelBody, heldWheelMachineAttempts, heldWheelType, heldWheelKokile);

        heldWheel = null;
        heldWheelProcessed = false;
        heldWheelDefective = false;
        heldWheelFlipAmount = 0f;
        Debug.Log("Zavod: wheel " + heldWheelType + " placed on the rollers. Processing started for 3 seconds.");
    }

    private void PlaceDefectiveWheelOnPlate(RaycastHit hit)
    {
        if (heldWheel == null)
            return;

        GameObject defectiveWheel = heldWheel;
        defectiveWheel.transform.SetParent(null, true);
        defectiveWheel.transform.position = new Vector3(
            hit.point.x,
            hit.collider.bounds.max.y + WheelThickness * 0.5f,
            hit.point.z);
        defectiveWheel.transform.rotation = Quaternion.identity;

        BoxCollider wheelCollider = defectiveWheel.AddComponent<BoxCollider>();
        wheelCollider.size = new Vector3(1.36f, WheelThickness, 1.36f);
        PrototypeLooseWheel scrapWheel = defectiveWheel.AddComponent<PrototypeLooseWheel>();
        scrapWheel.Initialize(heldWheelProcessed, true, heldWheelMachineAttempts, heldWheelType, heldWheelKokile);

        heldWheel = null;
        heldWheelProcessed = false;
        heldWheelDefective = false;
        heldWheelMachineAttempts = 0;
        heldWheelFlipAmount = 0f;
        Debug.Log("Zavod: defective wheel placed on the red scrap plate. Defective wheels can be stacked.");
    }

    private void PickUpYellowWheel(PrototypeRollerWheel rollerWheel)
    {
        if (rollerWheel == null || !rollerWheel.CanBePickedUp || playerCamera == null)
            return;

        GameObject wheelObject = rollerWheel.gameObject;
        int attempts = rollerWheel.MachineAttempts;
        string wheelType = rollerWheel.WheelType;
        string kokile = rollerWheel.Kokile;
        rollerWheel.PickUp(
            playerCamera,
            new Vector3(0.42f, -0.32f, 0.75f),
            Quaternion.Euler(0f, 0f, 90f));

        heldWheel = wheelObject;
        heldWheelProcessed = false;
        heldWheelMachineAttempts = attempts;
        heldWheelType = wheelType;
        heldWheelKokile = kokile;
        heldWheelFlipAmount = 0f;
    }

    private void CreateHeldWheel(bool processed, string wheelType, string kokile)
    {
        if (heldWheel != null || playerCamera == null)
            return;

        GameObject wheelRoot = new GameObject(processed ? "Held Processed Wheel" : "Held Black Wheel");
        wheelRoot.transform.SetParent(playerCamera, false);
        wheelRoot.transform.localPosition = new Vector3(0.42f, -0.32f, 0.75f);
        wheelRoot.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);

        GameObject tyre = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        tyre.name = "Black Wheel Body";
        tyre.transform.SetParent(wheelRoot.transform, false);
        tyre.transform.localPosition = Vector3.zero;
        tyre.transform.localRotation = Quaternion.identity;
        tyre.transform.localScale = new Vector3(0.68f, 0.11f, 0.68f);
        SetObjectColor(tyre, Color.black);
        RemoveCollider(tyre);

        if (processed)
        {
            GameObject processedFace = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            processedFace.name = "Grey Processed Wheel Face";
            processedFace.transform.SetParent(wheelRoot.transform, false);
            processedFace.transform.localPosition = new Vector3(0f, 0.111f, 0f);
            processedFace.transform.localRotation = Quaternion.identity;
            processedFace.transform.localScale = new Vector3(0.675f, 0.004f, 0.675f);
            SetObjectColor(processedFace, new Color(0.55f, 0.55f, 0.55f, 1f));
            RemoveCollider(processedFace);
        }

        WheelTypeUtility.CreateLabel(
            wheelRoot.transform,
            "Wheel Type Reverse Marking",
            (WheelTypeUtility.IsValid(wheelType) ? wheelType : "212") + "\n" +
                (WheelTypeUtility.IsValidKokile(kokile) ? kokile : "К1"),
            new Vector3(0.03f, -0.116f, -0.072f),
            new Vector3(-90f, 0f, 0f),
            60,
            Color.white,
            0.28f);

        TextMesh wheelTypeLabel = wheelRoot.transform.Find("Wheel Type Reverse Marking")?.GetComponent<TextMesh>();
        if (wheelTypeLabel != null)
            wheelTypeLabel.transform.localScale = new Vector3(0.28f, 0.28f, 0.28f);

        heldWheel = wheelRoot;
        heldWheelProcessed = processed;
        heldWheelDefective = false;
        heldWheelMachineAttempts = 0;
        heldWheelType = WheelTypeUtility.IsValid(wheelType) ? wheelType : "212";
        heldWheelKokile = WheelTypeUtility.IsValidKokile(kokile) ? kokile : "К1";
        heldWheelFlipAmount = 0f;
    }

    private static void SetObjectColor(GameObject target, Color color)
    {
        Renderer targetRenderer = target.GetComponent<Renderer>();
        if (targetRenderer == null)
            return;

        Material material = targetRenderer.material;
        material.color = color;
        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color"))
            material.SetColor("_Color", color);
    }

    private static void RemoveCollider(GameObject target)
    {
        Collider targetCollider = target.GetComponent<Collider>();
        if (targetCollider != null)
            Destroy(targetCollider);
    }

    private static void EnsureHoldRingTexture()
    {
        if (holdRingTexture != null) return;
        holdRingTexture = new Texture2D(96, 96, TextureFormat.RGBA32, false);
        holdRingTexture.wrapMode = TextureWrapMode.Clamp;
        holdRingTexture.filterMode = FilterMode.Bilinear;
    }

    private void UpdateHoldRingTexture(float progress)
    {
        const int resolution = 96;
        const float outerRadius = 43f;
        const float innerRadius = 34f;
        Color[] pixels = new Color[resolution * resolution];
        for (int y = 0; y < resolution; y++)
        for (int x = 0; x < resolution; x++)
        {
            float dx = x - (resolution - 1) * 0.5f;
            float dy = y - (resolution - 1) * 0.5f;
            float radius = Mathf.Sqrt(dx * dx + dy * dy);
            if (radius < innerRadius || radius > outerRadius) continue;
            float angle = Mathf.Atan2(dx, dy) * Mathf.Rad2Deg;
            if (angle < 0f) angle += 360f;
            if (angle <= progress * 360f)
                pixels[y * resolution + x] = Color.white;
        }
        holdRingTexture.SetPixels(pixels);
        holdRingTexture.Apply();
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