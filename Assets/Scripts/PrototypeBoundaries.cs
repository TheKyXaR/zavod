using UnityEngine;

/// <summary>
/// Creates temporary prototype boundaries, storage boxes, rollers and a defect-scrap plate.
/// </summary>
public static class PrototypeBoundaries
{
    private const float WallHeight = 6f;
    private const float WallThickness = 2f;
    private const float ClearGap = 7f;
    private const float WallLength = 5f;

    private const float BoxHeight = 3f;
    private const float BoxDepth = 1.5f;
    private const float BoxWidth = 2.5f;
    private const float BoxGap = 0.05f;

    private static readonly Color WallColor = new Color(0.12f, 0.35f, 0.9f);
    private static readonly Color BoxColor = Color.black;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void CreateBoundaries()
    {
        GameObject plane = GameObject.Find("Plane");
        Renderer floorRenderer = plane != null ? plane.GetComponent<Renderer>() : null;

        if (floorRenderer == null)
        {
            Debug.LogWarning("Zavod: Runtime boundaries skipped because a rendered GameObject named 'Plane' was not found.");
            return;
        }

        Bounds bounds = floorRenderer.bounds;
        float centerY = bounds.max.y + WallHeight * 0.5f;
        float offset = ClearGap * 0.5f + WallThickness * 0.5f;
        Vector3 wallScale = new Vector3(WallLength, WallHeight, WallThickness);

        GameObject north = CreateBox("Boundary North",
            new Vector3(bounds.center.x, centerY, bounds.center.z + offset), wallScale, WallColor);
        GameObject south = CreateBox("Boundary South",
            new Vector3(bounds.center.x, centerY, bounds.center.z - offset), wallScale, WallColor);

        if (north.GetComponent<PrototypeMachine>() == null)
            north.AddComponent<PrototypeMachine>();
        if (south.GetComponent<PrototypeMachine>() == null)
            south.AddComponent<PrototypeMachine>();

        // Exact world-space transforms from the user's Unity Inspector screenshots.
        // Left machine: blue housing, black bezel and white interactive face.
        CreateAngledSettingsHousing(north, "North Machine Settings Housing",
            "North Machine Settings Plate",
            new Vector3(-4.62f, 3.203f, 4.88f), -222.6f,
            new Vector3(0f, 0f, 0.5f), new Vector3(0.78f, 0.8f, 0.055f),
            new Vector3(0f, 0f, 0.56f), new Vector3(0.7f, 0.7f, 0.025f));

        // Right machine: mirrored housing and matching bezel/face transforms.
        CreateAngledSettingsHousing(south, "South Machine Settings Housing",
            "South Machine Settings Plate",
            new Vector3(0.627f, 3.203f, -1.475f), -42.2f,
            new Vector3(0f, 0f, 0.49f), new Vector3(0.78f, 0.8f, 0.055f),
            new Vector3(0f, 0f, 0.59f), new Vector3(0.7f, 0.7f, 0.025f));

        CreateMachineStartButton(north, "North Machine Start Button",
            new Vector3(0.15f, -0.3667f, -0.75f));
        CreateMachineStartButton(south, "South Machine Start Button",
            new Vector3(-0.15f, -0.3667f, 0.75f));

        // Large access doors on the aisle-facing sides of both CNC machines.
        CreateMachineDoor(north, "North Machine Access Door", -1f, -0.7f);
        CreateMachineDoor(south, "South Machine Access Door", 1f, -0.7f);

        // Add one small vertical yellow note plate to the north machine.
        GameObject notePlate = CreateBox("Yellow Machine Note Plate",
            north.transform.position,
            new Vector3(0.15f, 0.15f, 0.08f),
            new Color(1f, 0.78f, 0.12f));
        notePlate.transform.SetParent(north.transform, false);
        notePlate.transform.localPosition = new Vector3(0.23f, 0f, -0.5f);
        if (notePlate.GetComponent<MachineNoteBoard>() == null)
            notePlate.AddComponent<MachineNoteBoard>();

        CreateStorageBoxes(bounds);
        CreateExitBlock(bounds);
        CreateDefectScrapPlate(bounds);
    }


    private static void CreateMachineDoor(GameObject machine, string doorName, float faceDirection, float localX)
    {
        // The door is a separate, slightly proud panel on the machine's inner face.
        // Machine world dimensions are 5 x 6 x 2, so child transforms are compensated.
        GameObject frame = CreateBox(doorName + " Frame", Vector3.zero,
            new Vector3(1.72f, 4.82f, 0.14f), new Color(0.055f, 0.075f, 0.11f));
        frame.transform.SetParent(machine.transform, false);
        frame.transform.localPosition = new Vector3(localX / 5f, 0f, faceDirection * 0.535f);
        frame.transform.localRotation = Quaternion.identity;
        frame.transform.localScale = new Vector3(1.72f / 5f, 4.82f / 6f, 0.14f / 2f);

        GameObject leaf = CreateBox(doorName, Vector3.zero,
            new Vector3(1.56f, 4.66f, 0.08f), new Color(0.10f, 0.29f, 0.72f));
        leaf.transform.SetParent(machine.transform, false);
        leaf.transform.localPosition = new Vector3(localX / 5f, 0f, faceDirection * 0.575f);
        leaf.transform.localRotation = Quaternion.identity;
        leaf.transform.localScale = new Vector3(1.56f / 5f, 4.66f / 6f, 0.08f / 2f);

        // Slim vertical pull handle on the outer edge of the door.
        GameObject handle = CreateBox(doorName + " Handle", Vector3.zero,
            new Vector3(0.055f, 0.42f, 0.07f), new Color(0.12f, 0.13f, 0.15f));
        handle.transform.SetParent(machine.transform, false);
        handle.transform.localPosition = new Vector3((localX + 0.64f) / 5f, 0.02f, faceDirection * 0.598f);
        handle.transform.localRotation = Quaternion.identity;
        handle.transform.localScale = new Vector3(0.055f / 5f, 0.42f / 6f, 0.07f / 2f);
    }

    private static void CreateMachineStartButton(GameObject machine, string buttonName, Vector3 localPosition)
    {
        GameObject button = CreateBox(buttonName, machine.transform.position,
            new Vector3(0.3f, 1.6f, 0.3f), new Color(0.12f, 0.35f, 0.9f));
        button.transform.SetParent(machine.transform, false);
        // Exact local scale and position from the Unity Transform screenshots.
        button.transform.localScale = new Vector3(0.06f, 0.266667f, 0.15f);
        button.transform.localPosition = localPosition;
        button.transform.localRotation = Quaternion.identity;
        if (button.GetComponent<PrototypeMachineStartButton>() == null)
            button.AddComponent<PrototypeMachineStartButton>();
    }

    private static void CreateAngledSettingsHousing(
        GameObject machine, string housingName, string plateName,
        Vector3 worldPosition, float worldYaw,
        Vector3 bezelLocalPosition, Vector3 bezelLocalScale,
        Vector3 faceLocalPosition, Vector3 faceLocalScale)
    {
        // Blue console body uses the exact world-space transform supplied from Unity.
        GameObject housing = CreateBox(housingName, worldPosition,
            new Vector3(0.92f, 1.55f, 0.34f), WallColor);
        housing.transform.SetParent(null, true);
        housing.transform.position = worldPosition;
        housing.transform.rotation = Quaternion.Euler(0f, worldYaw, 0f);
        housing.transform.localScale = new Vector3(0.92f, 1.55f, 0.34f);

        // Black inset bezel.
        GameObject bezel = CreateBox(plateName + " Bezel", Vector3.zero,
            bezelLocalScale, new Color(0.10f, 0.11f, 0.13f));
        bezel.transform.SetParent(housing.transform, false);
        bezel.transform.localPosition = bezelLocalPosition;
        bezel.transform.localRotation = Quaternion.identity;
        bezel.transform.localScale = bezelLocalScale;

        // Light face plate, mounted just proud of the black bezel.
        GameObject plate = CreateBox(plateName, Vector3.zero,
            faceLocalScale, new Color(0.78f, 0.80f, 0.83f));
        plate.transform.SetParent(housing.transform, false);
        plate.transform.localPosition = faceLocalPosition;
        plate.transform.localRotation = Quaternion.identity;
        plate.transform.localScale = faceLocalScale;

        PrototypeMachineSettingsBoard board = plate.GetComponent<PrototypeMachineSettingsBoard>();
        if (board == null)
            board = plate.AddComponent<PrototypeMachineSettingsBoard>();
        board.Initialize(machine.GetComponent<PrototypeMachine>());
    }

    private static void CreateMachineSettingsPlate(GameObject machine, string plateName, float localZ, float rotationY)
    {
        GameObject plate = CreateBox(plateName, machine.transform.position,
            new Vector3(0.10f, 0.10f, 0.08f), new Color(0.55f, 0.58f, 0.62f));
        plate.transform.SetParent(machine.transform, false);
        plate.transform.localPosition = new Vector3(-0.23f, 0f, localZ);
        plate.transform.localRotation = Quaternion.Euler(0f, rotationY, 0f);

        if (plate.GetComponent<PrototypeMachineSettingsBoard>() == null)
            plate.AddComponent<PrototypeMachineSettingsBoard>();
    }

    private static void CreateStorageBoxes(Bounds floorBounds)
    {
        float centerX = floorBounds.center.x + 4.5f;
        float centerZ = floorBounds.center.z;
        float centerY = floorBounds.max.y + BoxHeight * 0.5f;
        float separation = BoxWidth * 0.5f + BoxGap * 0.5f;

        GameObject first = CreateBox("Black Storage Box 1",
            new Vector3(centerX, centerY, centerZ - separation),
            new Vector3(BoxDepth, BoxHeight, BoxWidth), BoxColor);

        GameObject second = CreateBox("Black Storage Box 2",
            new Vector3(centerX, centerY, centerZ + separation),
            new Vector3(BoxDepth, BoxHeight, BoxWidth), BoxColor);

        if (first.GetComponent<PrototypeBoxTargeting>() == null)
            first.AddComponent<PrototypeBoxTargeting>();
        if (second.GetComponent<PrototypeBoxTargeting>() == null)
            second.AddComponent<PrototypeBoxTargeting>();

        if (first.GetComponent<PrototypePalletInventory>() == null)
            first.AddComponent<PrototypePalletInventory>();
        if (second.GetComponent<PrototypePalletInventory>() == null)
            second.AddComponent<PrototypePalletInventory>();
    }

    private static void CreateExitBlock(Bounds floorBounds)
    {
        const float length = 7f;
        const float width = 3f;
        const float height = 1.6f;

        Vector3 position = new Vector3(
            -8.5f,
            floorBounds.max.y + height * 0.5f,
            floorBounds.center.z);

        CreateBox("Grey Exit Block", position,
            new Vector3(length, height, width),
            new Color(0.38f, 0.38f, 0.38f));
    }

    private static void CreateDefectScrapPlate(Bounds floorBounds)
    {
        const float plateSize = 1f;
        const float plateThickness = 0.08f;
        float boxesCenterX = floorBounds.center.x + 4.5f;

        // Place the one-metre red plate on the floor just to the inner/left side of the black boxes.
        Vector3 position = new Vector3(
            2.05f,
            1f,
            6f);

        CreateBox("Red Defect Scrap Plate", position,
            new Vector3(plateSize, plateThickness, plateSize),
            new Color(0.85f, 0.05f, 0.05f));
    }

    private static GameObject CreateBox(string objectName, Vector3 position, Vector3 scale, Color color)
    {
        GameObject existing = GameObject.Find(objectName);
        if (existing != null)
            return existing;

        GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = objectName;
        box.transform.position = position;
        box.transform.rotation = Quaternion.identity;
        box.transform.localScale = scale;

        Renderer boxRenderer = box.GetComponent<Renderer>();
        if (boxRenderer != null)
        {
            Material material = boxRenderer.material;
            material.color = color;
            if (material.HasProperty("_BaseColor"))
                material.SetColor("_BaseColor", color);
            if (material.HasProperty("_Color"))
                material.SetColor("_Color", color);
        }

        return box;
    }
}