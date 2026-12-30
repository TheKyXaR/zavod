using UnityEngine;

/// <summary>
/// Creates temporary prototype boundaries and two black storage boxes at runtime.
/// </summary>
public static class PrototypeBoundaries
{
    private const float WallHeight = 6f;
    private const float WallThickness = 2f;
    private const float ClearGap = 7f;
    private const float WallLength = 5f;

    // Storage boxes: eye-level height, same dimensions, with a narrow non-passable gap.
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

        CreateStorageBoxes(bounds);
        CreateExitBlock(bounds);

        // The old optional image feature is intentionally not used.
    }

    private static void CreateStorageBoxes(Bounds floorBounds)
    {
        // Place the pair on the +X free side of the central work area.
        // Their combined width is 5.05 m, leaving only a 5 cm gap.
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
    }


    private static void CreateExitBlock(Bounds floorBounds)
    {
        const float length = 7f;
        const float width = 3f;
        const float height = 1.6f;

        // The only exit is on the +X side. Start the block beyond the
        // outside edge of the two black storage boxes so it does not cross them.
        // Storage boxes are centered at +4.5 X and have 1.5 m depth.
        const float storageBoxesCenterOffsetX = 4.5f;
        const float storageBoxesDepth = 1.5f;
        const float clearGapAfterBoxes = 0.1f;
        float blockStartX = floorBounds.center.x
            + storageBoxesCenterOffsetX
            + storageBoxesDepth * 0.5f
            + clearGapAfterBoxes;

        Vector3 position = new Vector3(
            blockStartX + length * 0.5f,
            floorBounds.max.y + height * 0.5f,
            floorBounds.center.z);

        CreateBox("Grey Exit Block", position,
            new Vector3(length, height, width),
            new Color(0.38f, 0.38f, 0.38f));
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