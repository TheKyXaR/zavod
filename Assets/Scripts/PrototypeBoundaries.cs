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

        GameObject north = CreateMachineBody("Boundary North",
            new Vector3(bounds.center.x, centerY, bounds.center.z + offset), -0.7f, -1f);
        GameObject south = CreateMachineBody("Boundary South",
            new Vector3(bounds.center.x, centerY, bounds.center.z - offset), 0.7f, 1f);

        CreateAngledSettingsHousing(north, "North Machine Settings Housing",
            "North Machine Settings Plate",
            new Vector3(-4.62f, 3.203f, 4.88f), -222.6f,
            new Vector3(0f, 0f, 0.5f), new Vector3(0.78f, 0.8f, 0.055f),
            new Vector3(0f, 0f, 0.56f), new Vector3(0.7f, 0.7f, 0.025f));

        CreateAngledSettingsHousing(south, "South Machine Settings Housing",
            "South Machine Settings Plate",
            new Vector3(0.627f, 3.203f, -1.475f), -42.2f,
            new Vector3(0f, 0f, 0.49f), new Vector3(0.78f, 0.8f, 0.055f),
            new Vector3(0f, 0f, 0.59f), new Vector3(0.7f, 0.7f, 0.025f));

        CreateMachineStartButton(north, "North Machine Start Button",
            new Vector3(0.15f, -0.3667f, -0.75f));
        CreateMachineStartButton(south, "South Machine Start Button",
            new Vector3(-0.15f, -0.3667f, 0.75f));

        CreateMachineDoor(north, "North Machine Access Door", -1f, -0.7f);
        CreateMachineDoor(south, "South Machine Access Door", 1f, 0.7f);

        GameObject notePlate = CreateBox("Yellow Machine Note Plate",
            north.transform.position,
            new Vector3(0.15f, 0.15f, 0.08f),
            new Color(1f, 0.78f, 0.12f));
        notePlate.transform.SetParent(north.transform, false);
        notePlate.transform.localPosition = new Vector3(0.23f, 0f, -0.5f);
        if (notePlate.GetComponent<MachineNoteBoard>() == null)
            notePlate.AddComponent<MachineNoteBoard>();

        CreateChipBins(north, south, bounds);
        CreateOilTanks(north, south);
        CreateOilFunnel(bounds);
        CreateStorageBoxes(bounds);
        CreateExitBlock(bounds);
        CreateDefectScrapPlate(bounds);
    }

    private static GameObject CreateMachineBody(
        string machineName, Vector3 worldPosition, float doorCenterX, float faceDirection)
    {
        GameObject existing = GameObject.Find(machineName);
        if (existing != null && existing.GetComponent<PrototypeMachine>() != null)
            return existing;

        GameObject root = new GameObject(machineName);
        root.transform.position = worldPosition;
        root.transform.rotation = Quaternion.identity;
        root.transform.localScale = new Vector3(WallLength, WallHeight, WallThickness);

        const float doorWidth = 1.72f;
        const float doorHeight = 4.82f;
        const float frontDepth = 0.20f;
        const float backDepth = 0.28f;
        const float sideThickness = 0.22f;
        const float topBottomThickness = 0.22f;
        const float halfWidth = WallLength * 0.5f;
        const float halfHeight = WallHeight * 0.5f;
        float doorMinX = doorCenterX - doorWidth * 0.5f;
        float doorMaxX = doorCenterX + doorWidth * 0.5f;
        float doorBottom = -doorHeight * 0.5f;
        float doorTop = doorHeight * 0.5f;

        AddMachineShellSection(root, machineName + " Back Wall",
            new Vector3(0f, 0f, -faceDirection * (WallThickness * 0.5f - backDepth * 0.5f)),
            new Vector3(WallLength, WallHeight, backDepth));
        AddMachineShellSection(root, machineName + " Side Left",
            new Vector3(-halfWidth + sideThickness * 0.5f, 0f, 0f),
            new Vector3(sideThickness, WallHeight, WallThickness));
        AddMachineShellSection(root, machineName + " Side Right",
            new Vector3(halfWidth - sideThickness * 0.5f, 0f, 0f),
            new Vector3(sideThickness, WallHeight, WallThickness));
        AddMachineShellSection(root, machineName + " Top",
            new Vector3(0f, halfHeight - topBottomThickness * 0.5f, 0f),
            new Vector3(WallLength, topBottomThickness, WallThickness));
        AddMachineShellSection(root, machineName + " Bottom",
            new Vector3(0f, -halfHeight + topBottomThickness * 0.5f, 0f),
            new Vector3(WallLength, topBottomThickness, WallThickness));

        float leftWidth = doorMinX + halfWidth;
        float rightWidth = halfWidth - doorMaxX;
        float lowerHeight = doorBottom + halfHeight;
        float upperHeight = halfHeight - doorTop;
        float frontZ = faceDirection * (WallThickness * 0.5f - frontDepth * 0.5f);

        AddMachineShellSection(root, machineName + " Front Left",
            new Vector3(-halfWidth + leftWidth * 0.5f, 0f, frontZ),
            new Vector3(leftWidth, WallHeight, frontDepth));
        AddMachineShellSection(root, machineName + " Front Right",
            new Vector3(doorMaxX + rightWidth * 0.5f, 0f, frontZ),
            new Vector3(rightWidth, WallHeight, frontDepth));
        AddMachineShellSection(root, machineName + " Front Top",
            new Vector3(doorCenterX, doorTop + upperHeight * 0.5f, frontZ),
            new Vector3(doorWidth, upperHeight, frontDepth));
        AddMachineShellSection(root, machineName + " Front Bottom",
            new Vector3(doorCenterX, -halfHeight + lowerHeight * 0.5f, frontZ),
            new Vector3(doorWidth, lowerHeight, frontDepth));

        root.AddComponent<PrototypeMachine>();
        CreateMachineSpindle(machineName, machineName == "Boundary South");
        return root;
    }

    private static void CreateMachineSpindle(string machineName, bool mirrorAcrossY)
    {
        float spindleX = mirrorAcrossY ? -1.24f : -2.7f;
        float spindleZ = mirrorAcrossY ? -2.7f : 6.1f;

        GameObject spindle = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        spindle.name = machineName + " Wheel Spindle";
        spindle.transform.position = new Vector3(spindleX, 2.717f, spindleZ);
        spindle.transform.rotation = Quaternion.Euler(0f, 0f, -180f);
        spindle.transform.localScale = new Vector3(1f, 0.1f, 1f);
        SetRuntimeColor(spindle, new Color(0.32f, 0.35f, 0.39f));
        PrototypeMachineSpindle spindleTarget = spindle.AddComponent<PrototypeMachineSpindle>();
        spindleTarget.Initialize(GameObject.Find(machineName).GetComponent<PrototypeMachine>());

        GameObject head = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        head.name = machineName + " Spindle Head";
        head.transform.position = new Vector3(spindleX, 2.91874f, spindleZ);
        head.transform.rotation = Quaternion.Euler(0f, 0f, -180f);
        head.transform.localScale = new Vector3(0.11f, 0.32f, 0.11f);
        head.transform.SetParent(spindle.transform, true);
        head.AddComponent<PrototypeMachineSpindle>().Initialize(
            GameObject.Find(machineName).GetComponent<PrototypeMachine>());
        SetRuntimeColor(head, new Color(0.16f, 0.18f, 0.21f));
    }

    private static void SetRuntimeColor(GameObject target, Color color)
    {
        Renderer renderer = target.GetComponent<Renderer>();
        if (renderer == null) return;
        Material material = renderer.material;
        material.color = color;
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color")) material.SetColor("_Color", color);
    }

    private static void AddMachineShellSection(
        GameObject root, string sectionName, Vector3 localWorldPosition, Vector3 worldSize)
    {
        GameObject section = CreateBox(sectionName, Vector3.zero, worldSize, WallColor);
        section.transform.SetParent(root.transform, false);
        section.transform.localPosition = new Vector3(
            localWorldPosition.x / WallLength,
            localWorldPosition.y / WallHeight,
            localWorldPosition.z / WallThickness);
        section.transform.localRotation = Quaternion.identity;
        section.transform.localScale = new Vector3(
            worldSize.x / WallLength,
            worldSize.y / WallHeight,
            worldSize.z / WallThickness);
    }

    private static void CreateMachineDoor(GameObject machine, string doorName, float faceDirection, float localX)
    {
        const float faceSurface = 0.5f;
        const float leafDepth = 0.012f;
        const float recessDepth = 0.03f;

        GameObject leaf = CreateBox(doorName, Vector3.zero,
            new Vector3(1.56f, 4.66f, leafDepth), new Color(0.10f, 0.29f, 0.72f));
        leaf.transform.SetParent(machine.transform, false);
        Vector3 closedPosition = new Vector3(localX / 5f, 0f,
            faceDirection * (faceSurface - recessDepth - leafDepth * 0.5f));
        leaf.transform.localPosition = closedPosition;
        leaf.transform.localRotation = Quaternion.identity;
        leaf.transform.localScale = new Vector3(1.56f / 5f, 4.66f / 6f, leafDepth / 2f);

        PrototypeMachineDoor door = machine.GetComponent<PrototypeMachineDoor>();
        if (door == null) door = machine.AddComponent<PrototypeMachineDoor>();
        float openX = machine.name == "Boundary North" ? 0.19f : -0.19f;
        door.Configure(leaf.transform, closedPosition, openX);
    }

    private static void CreateMachineStartButton(GameObject machine, string buttonName, Vector3 localPosition)
    {
        GameObject button = CreateBox(buttonName, machine.transform.position,
            new Vector3(0.3f, 1.6f, 0.3f), new Color(0.12f, 0.35f, 0.9f));
        button.transform.SetParent(machine.transform, false);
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
        GameObject housing = CreateBox(housingName, worldPosition,
            new Vector3(0.92f, 1.55f, 0.34f), WallColor);
        housing.transform.SetParent(null, true);
        housing.transform.position = worldPosition;
        housing.transform.rotation = Quaternion.Euler(0f, worldYaw, 0f);
        housing.transform.localScale = new Vector3(0.92f, 1.55f, 0.34f);

        GameObject bezel = CreateBox(plateName + " Bezel", Vector3.zero,
            bezelLocalScale, new Color(0.10f, 0.11f, 0.13f));
        bezel.transform.SetParent(housing.transform, false);
        bezel.transform.localPosition = bezelLocalPosition;
        bezel.transform.localRotation = Quaternion.identity;
        bezel.transform.localScale = bezelLocalScale;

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

    private static void CreateChipBins(GameObject north, GameObject south, Bounds floorBounds)
    {
        const float binWidth = WallLength * 0.5f;
        const float binLength = WallThickness;
        const float binHeight = 2.2f;
        const float wall = 0.08f;
        const float gap = 0.1f;

        float floorY = floorBounds.max.y;
        float halfDepth = WallThickness * 0.5f;
        float halfLength = binLength * 0.5f;
        Vector3 northPosition = new Vector3(north.transform.position.x,
            floorY + binHeight * 0.5f,
            north.transform.position.z + halfDepth + halfLength + gap);
        Vector3 southPosition = new Vector3(south.transform.position.x,
            floorY + binHeight * 0.5f,
            south.transform.position.z - halfDepth - halfLength - gap);

        CreateHollowChipBin("North Machine Chip Bin", northPosition, binWidth, binLength, binHeight, wall);
        CreateHollowChipBin("South Machine Chip Bin", southPosition, binWidth, binLength, binHeight, wall);
    }

    private static void CreateHollowChipBin(
        string binName, Vector3 position, float width, float length, float height, float wall)
    {
        GameObject existing = GameObject.Find(binName);
        if (existing != null) return;

        GameObject root = new GameObject(binName);
        root.transform.position = position;
        Color blue = new Color(0.12f, 0.35f, 0.9f);

        CreateBinPart(root, "Bottom", new Vector3(0f, -height * 0.5f + wall * 0.5f, 0f),
            new Vector3(width, wall, length), blue);
        CreateBinPart(root, "Left Wall", new Vector3(-width * 0.5f + wall * 0.5f, 0f, 0f),
            new Vector3(wall, height, length), blue);
        CreateBinPart(root, "Right Wall", new Vector3(width * 0.5f - wall * 0.5f, 0f, 0f),
            new Vector3(wall, height, length), blue);
        CreateBinPart(root, "Front Wall", new Vector3(0f, 0f, -length * 0.5f + wall * 0.5f),
            new Vector3(width, height, wall), blue);
        CreateBinPart(root, "Back Wall", new Vector3(0f, 0f, length * 0.5f - wall * 0.5f),
            new Vector3(width, height, wall), blue);

        root.AddComponent<PrototypeChipBin>();
    }

    private static void CreateBinPart(
        GameObject root, string partName, Vector3 localPosition, Vector3 localScale, Color color)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = partName;
        part.transform.SetParent(root.transform, false);
        part.transform.localPosition = localPosition;
        part.transform.localRotation = Quaternion.identity;
        part.transform.localScale = localScale;
        SetRuntimeColor(part, color);
    }

    private static void CreateOilTanks(GameObject north, GameObject south)
    {
        // Exact world-space transforms from the user's Inspector screenshots.
        CreateOilTank("North Machine Oil Tank",
            new Vector3(-0.312203f, 2.37026f, 7.36f), 0f);
        CreateOilTank("South Machine Oil Tank",
            new Vector3(-3.712203f, 2.37026f, -3.92f), 180f);
    }

    private static void CreateOilTank(string tankName, Vector3 position, float rotationY)
    {
        GameObject tank = GameObject.Find(tankName);
        if (tank == null)
            tank = GameObject.CreatePrimitive(PrimitiveType.Cylinder);

        tank.name = tankName;
        tank.transform.SetParent(null, true);
        tank.transform.position = position;
        tank.transform.rotation = Quaternion.Euler(0f, rotationY, 0f);
        tank.transform.localScale = new Vector3(0.42f, 0.62f, 0.42f);
        SetRuntimeColor(tank, new Color(0.24f, 0.27f, 0.3f));

        GameObject cap = GameObject.Find(tankName + " Cap");
        if (cap == null)
            cap = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        cap.name = tankName + " Cap";
        cap.transform.SetParent(tank.transform, false);
        cap.transform.localPosition = new Vector3(0f, 0.9f, 0f);
        cap.transform.localRotation = Quaternion.identity;
        cap.transform.localScale = new Vector3(0.38f, 0.12f, 0.38f);
        SetRuntimeColor(cap, new Color(0.12f, 0.14f, 0.16f));

        GameObject sightGlass = GameObject.Find(tankName + " Oil Level");
        if (sightGlass == null)
            sightGlass = GameObject.CreatePrimitive(PrimitiveType.Cube);
        sightGlass.name = tankName + " Oil Level";
        sightGlass.transform.SetParent(tank.transform, false);
        sightGlass.transform.localPosition = new Vector3(0f, 0f, 0.505f);
        sightGlass.transform.localRotation = Quaternion.identity;
        sightGlass.transform.localScale = new Vector3(0.1f, 0.72f, 0.035f);
        SetRuntimeColor(sightGlass, new Color(0.85f, 0.55f, 0.08f));

        if (tank.GetComponent<PrototypeOilTank>() == null)
            tank.AddComponent<PrototypeOilTank>();
    }

    private static void CreateOilFunnel(Bounds floorBounds)
    {
        const string funnelName = "Oil Refill Funnel";
        if (GameObject.Find(funnelName) != null) return;

        Vector3 position = new Vector3(-5.5f, floorBounds.max.y + 0.18f, floorBounds.center.z + 1.8f);
        GameObject handle = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        handle.name = funnelName;
        handle.transform.position = position;
        handle.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        handle.transform.localScale = new Vector3(0.09f, 0.28f, 0.09f);
        SetRuntimeColor(handle, new Color(0.72f, 0.74f, 0.77f));

        GameObject mouth = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        mouth.name = "Oil Funnel Mouth";
        mouth.transform.SetParent(handle.transform, false);
        mouth.transform.localPosition = new Vector3(0f, -0.62f, 0f);
        mouth.transform.localRotation = Quaternion.identity;
        mouth.transform.localScale = new Vector3(0.34f, 0.12f, 0.34f);
        SetRuntimeColor(mouth, new Color(0.72f, 0.74f, 0.77f));

        if (handle.GetComponent<PrototypeOilFunnel>() == null)
            handle.AddComponent<PrototypeOilFunnel>();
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

        Vector3 position = new Vector3(-8.5f,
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
        Vector3 position = new Vector3(2.05f, 1f, 6f);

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