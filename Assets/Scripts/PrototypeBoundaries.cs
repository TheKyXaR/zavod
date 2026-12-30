using UnityEngine;

/// <summary>
/// Temporary runtime fallback for prototype boundaries.
/// Use Zavod > Scene Setup > Create Prototype Boundaries to save them permanently in the scene.
/// </summary>
public static class PrototypeBoundaries
{
    private const float WallHeight = 6f;
    private const float WallThickness = 2f;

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

        CreateWall(
            "Boundary North",
            new Vector3(bounds.center.x, centerY, bounds.max.z - WallThickness * 0.5f),
            new Vector3(bounds.size.x, WallHeight, WallThickness));

        CreateWall(
            "Boundary South",
            new Vector3(bounds.center.x, centerY, bounds.min.z + WallThickness * 0.5f),
            new Vector3(bounds.size.x, WallHeight, WallThickness));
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
    }
}
