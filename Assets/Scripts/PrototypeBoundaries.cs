using UnityEngine;

/// <summary>
/// Creates two temporary prototype walls at runtime.
/// The clear space between their inner faces is five metres.
/// Each wall is three metres long.
/// </summary>
public static class PrototypeBoundaries
{
    private const float WallHeight = 6f;
    private const float WallThickness = 2f;
    private const float ClearGap = 5f;
    private const float WallLength = 3f;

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

        CreateWall(
            "Boundary North",
            new Vector3(bounds.center.x, centerY, bounds.center.z + offset),
            wallScale);

        CreateWall(
            "Boundary South",
            new Vector3(bounds.center.x, centerY, bounds.center.z - offset),
            wallScale);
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
