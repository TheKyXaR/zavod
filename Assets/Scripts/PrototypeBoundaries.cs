using UnityEngine;

/// <summary>
/// Creates two temporary blue prototype walls at runtime.
/// The clear gap between their inner faces is seven metres.
/// Each wall is five metres long and two metres thick.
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

        CreateWall("Boundary North",
            new Vector3(bounds.center.x, centerY, bounds.center.z + offset), wallScale);
        CreateWall("Boundary South",
            new Vector3(bounds.center.x, centerY, bounds.center.z - offset), wallScale);
    }

    private static void CreateWall(string wallName, Vector3 position, Vector3 scale)
    {
        if (GameObject.Find(wallName) != null)
            return;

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
    }
}
