#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Adds permanent prototype walls to the currently open scene.
/// </summary>
public static class PrototypeBoundariesEditor
{
    private const float WallHeight = 6f;
    private const float WallThickness = 2f;
    private const float ClearGap = 3f;
    private const float EndMargin = 3f;

    [MenuItem("Zavod/Scene Setup/Create Prototype Boundaries")]
    private static void CreateBoundaries()
    {
        GameObject plane = GameObject.Find("Plane");
        if (plane == null)
        {
            Debug.LogError("Zavod: Could not find a GameObject named 'Plane' in the open scene.");
            return;
        }

        Renderer floorRenderer = plane.GetComponent<Renderer>();
        if (floorRenderer == null)
        {
            Debug.LogError("Zavod: The Plane has no Renderer, so its world bounds cannot be measured.");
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

        CreateOrUpdateWall(
            "Boundary North",
            new Vector3(bounds.center.x, centerY, bounds.center.z + offset),
            wallScale);

        CreateOrUpdateWall(
            "Boundary South",
            new Vector3(bounds.center.x, centerY, bounds.center.z - offset),
            wallScale);

        EditorSceneManager.MarkSceneDirty(plane.scene);
        EditorSceneManager.SaveScene(plane.scene);
        Debug.Log("Zavod: Prototype boundaries were added to the scene and saved.");
    }

    private static void CreateOrUpdateWall(string wallName, Vector3 position, Vector3 scale)
    {
        GameObject wall = GameObject.Find(wallName);
        if (wall == null)
        {
            wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Undo.RegisterCreatedObjectUndo(wall, "Create " + wallName);
        }

        wall.name = wallName;
        wall.transform.position = position;
        wall.transform.rotation = Quaternion.identity;
        wall.transform.localScale = scale;

        BoxCollider boxCollider = wall.GetComponent<BoxCollider>();
        if (boxCollider == null)
            boxCollider = wall.AddComponent<BoxCollider>();

        boxCollider.enabled = true;
    }
}
#endif
