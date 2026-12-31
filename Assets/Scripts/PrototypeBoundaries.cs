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

        // Put both consoles at the left end of each machine, facing the roller/work area.
        // The opposite yaw signs mirror the 25-degree angle for the two machine faces.
        CreateAngledSettingsHousing(north, "North Machine Settings Housing",
            "North Machine Settings Plate", new Vector3(-0.48f, 0f, -0.5f), -155f);
        CreateAngledSettingsHousing(south, "South Machine Settings Housing",
            "South Machine Settings Plate", new Vector3(-0.48f, 0f, 0.5f), -25f);

        CreateMachineStartButton(north, "North Machine Start Button",
            new Vector3(0.15f, -0.3667f, -0.75f));
        CreateMachineStartButton(south, "South Machine Start Button",
            new Vector3(-0.15f, -0.3667f, 0.75f));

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
        Vector3 localPosition, float rotationY)
    {
        // Blue angled console housing, approximately 0.9 m wide and 1.6 m tall.
        GameObject housing = CreateBox(housingName, machine.transform.position,
            new Vector3(0.9f, 1.6f, 0.3f), WallColor);
        housing.transform.SetParent(machine.transform, false);
        housing.transform.localPosition = localPosition;
        housing.transform.localRotation = Quaternion.Euler(0f, rotationY, 0f);
        // Machine roots are scaled (5, 6, 2): compensate to preserve world dimensions.
        housing.transform.localScale = new Vector3(0.18f, 0.266667f, 0.15f);

        GameObject plate = CreateBox(plateName, housing.transform.position,
            new Vector3(0.72f, 1.28f, 0.025f), new Color(0.55f, 0.58f, 0.62f));
        plate.transform.SetParent(housing.transform, false);
        plate.transform.localPosition = new Vector3(0f, 0f, 0.51f);
        plate.transform.localRotation = Quaternion.identity;
        // The panel sits on the outward-facing slanted surface of the housing.
        plate.transform.localScale = new Vector3(0.8f, 0.8f, 0.08f);

        if (plate.GetComponent<PrototypeMachineSettingsBoard>() == null)
            plate.AddComponent<PrototypeMachineSettingsBoard>();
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