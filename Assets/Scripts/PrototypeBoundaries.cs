using UnityEngine;

/// <summary>
/// Creates two temporary prototype walls at runtime.
/// There are three metres of clear space between the inner faces,
/// and each wall stops three metres before both ends of the floor.
/// </summary>
public static class PrototypeBoundaries
{
    private const float WallHeight = 6f;
    private const float WallThickness = 2f;
    private const float ClearGap = 3f;
    private const float EndMargin = 3f;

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
        float wallLength = bounds.size.x - EndMargin * 2f;

        if (wallLength <= 0f)
        {
            Debug.LogError("Zavod: The Plane is too short for the requested boundary end margins.");
            return;
        }

        float centerY = bounds.max.y + WallHeight * 0.5f;
        float offset = ClearGap * 0.5f + WallThickness * 0.5f;
        Vector3 wallScale = new Vector3(wallLength, WallHeight, WallThickness);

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
