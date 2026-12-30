#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Adds permanent blue prototype walls to the currently open scene.
/// </summary>
public static class PrototypeBoundariesEditor
{
    private const float WallHeight = 6f;
    private const float WallThickness = 2f;
    private const float ClearGap = 7f;
    private const float WallLength = 5f;

    private static readonly Color WallColor = new Color(0.12f, 0.35f, 0.9f);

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
        float centerY = bounds.max.y + WallHeight * 0.5f;
        float offset = ClearGap * 0.5f + WallThickness * 0.5f;
        Vector3 wallScale = new Vector3(WallLength, WallHeight, WallThickness);

        CreateOrUpdateWall("Boundary North",
            new Vector3(bounds.center.x, centerY, bounds.center.z + offset), wallScale);
        CreateOrUpdateWall("Boundary South",
            new Vector3(bounds.center.x, centerY, bounds.center.z - offset), wallScale);

        EditorSceneManager.MarkSceneDirty(plane.scene);
        EditorSceneManager.SaveScene(plane.scene);
        Debug.Log("Zavod: Blue prototype boundaries were added to the scene and saved.");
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

        Renderer wallRenderer = wall.GetComponent<Renderer>();
        if (wallRenderer != null)
        {
            Material material = wallRenderer.sharedMaterial;
            if (material == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) shader = Shader.Find("Standard");
                material = new Material(shader);
            }

            material.color = WallColor;
            if (material.HasProperty("_BaseColor"))
                material.SetColor("_BaseColor", WallColor);
            if (material.HasProperty("_Color"))
                material.SetColor("_Color", WallColor);
            wallRenderer.sharedMaterial = material;
        }
    }
}
#endif
