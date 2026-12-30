using UnityEngine;

/// <summary>
/// Creates two solid barriers along opposite edges of the prototype floor.
/// The current floor is a Unity Plane scaled to 10 x 10 (100 x 100 world units).
/// </summary>
public static class PrototypeBoundaries
{
    private const float FloorHalfSize = 50f;
    private const float WallHeight = 6f;
    private const float WallThickness = 2f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void CreateBoundaries()
    {
        CreateWall(
            "Boundary North",
            new Vector3(0f, WallHeight * 0.5f, FloorHalfSize - WallThickness * 0.5f));

        CreateWall(
            "Boundary South",
            new Vector3(0f, WallHeight * 0.5f, -FloorHalfSize + WallThickness * 0.5f));
    }

    private static void CreateWall(string wallName, Vector3 position)
    {
        if (GameObject.Find(wallName) != null)
            return;

        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = wallName;
        wall.transform.position = position;
        wall.transform.localScale = new Vector3(
            FloorHalfSize * 2f,
            WallHeight,
            WallThickness);

        // CreatePrimitive adds a BoxCollider automatically.
        // Keep it enabled so the CharacterController cannot pass through the wall.
        BoxCollider boxCollider = wall.GetComponent<BoxCollider>();
        if (boxCollider != null)
            boxCollider.enabled = true;
    }
}
