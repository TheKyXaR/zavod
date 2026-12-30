using UnityEngine;

/// <summary>
/// Creates two temporary blue prototype walls at runtime and displays the
/// same CNC machine image on the inward-facing side of each wall.
/// Place the image at Assets/Resources/CNC_Machine_Front.jpg.
/// </summary>
public static class PrototypeBoundaries
{
    private const float WallHeight = 6f;
    private const float WallThickness = 2f;
    private const float ClearGap = 7f;
    private const float WallLength = 5f;

    private static readonly Color WallColor = new Color(0.12f, 0.35f, 0.9f);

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

        GameObject north = CreateWall("Boundary North",
            new Vector3(bounds.center.x, centerY, bounds.center.z + offset), wallScale);
        GameObject south = CreateWall("Boundary South",
            new Vector3(bounds.center.x, centerY, bounds.center.z - offset), wallScale);

        // The north wall faces the corridor toward -Z; the south wall faces +Z.
        if (north != null)
            AttachCncImage(north, -1f);
        if (south != null)
            AttachCncImage(south, 1f);
    }

    private static GameObject CreateWall(string wallName, Vector3 position, Vector3 scale)
    {
        GameObject existing = GameObject.Find(wallName);
        if (existing != null)
            return existing;

        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = wallName;
        wall.transform.position = position;
        wall.transform.rotation = Quaternion.identity;
        wall.transform.localScale = scale;

        Renderer wallRenderer = wall.GetComponent<Renderer>();
        if (wallRenderer != null)
        {
            Material material = wallRenderer.material;
            material.color = WallColor;
            if (material.HasProperty("_BaseColor"))
                material.SetColor("_BaseColor", WallColor);
            if (material.HasProperty("_Color"))
                material.SetColor("_Color", WallColor);
        }

        return wall;
    }

    private static void AttachCncImage(GameObject wall, float inwardZDirection)
    {
        Texture2D texture = Resources.Load<Texture2D>("CNC_Machine_Front");
        if (texture == null)
        {
            Debug.LogWarning("Zavod: CNC image not found. Add CNC_Machine_Front.jpg to Assets/Resources/.");
            return;
        }

        string displayName = wall.name + " CNC Image";
        if (wall.transform.Find(displayName) != null)
            return;

        GameObject display = GameObject.CreatePrimitive(PrimitiveType.Quad);
        display.name = displayName;
        display.transform.SetParent(wall.transform, false);
        display.transform.localPosition = new Vector3(0f, 0f,
            inwardZDirection * (WallThickness * 0.5f + 0.006f));
        display.transform.localRotation = inwardZDirection > 0f
            ? Quaternion.identity
            : Quaternion.Euler(0f, 180f, 0f);
        display.transform.localScale = new Vector3(WallLength - 0.25f, WallHeight - 0.25f, 1f);

        Collider displayCollider = display.GetComponent<Collider>();
        if (displayCollider != null)
            Object.Destroy(displayCollider);

        Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader == null)
            shader = Shader.Find("Unlit/Texture");
        if (shader == null)
            shader = Shader.Find("Sprites/Default");

        Material imageMaterial = new Material(shader);
        imageMaterial.mainTexture = texture;
        imageMaterial.color = Color.white;
        display.GetComponent<Renderer>().material = imageMaterial;
    }
}
