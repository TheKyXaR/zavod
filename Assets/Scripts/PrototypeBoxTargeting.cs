using UnityEngine;

/// <summary>
/// First-person center-screen targeting and blue edge highlighting for storage boxes.
/// </summary>
public sealed class PrototypeBoxTargeting : MonoBehaviour
{
    private const float TargetDistance = 6f;
    private const float OutlineWidth = 0.035f;
    private static readonly Color OutlineColor = new Color(0.05f, 0.45f, 1f, 1f);

    private Camera viewCamera;
    private LineRenderer[] edges;
    private Material lineMaterial;
    private bool isHighlighted;

    private static PrototypeBoxTargeting highlightedBox;

    private static readonly int[,] EdgeCorners =
    {
        {0,1},{0,2},{0,4},{1,3},{1,5},{2,3},
        {2,6},{3,7},{4,5},{4,6},{5,7},{6,7}
    };

    private void Awake()
    {
        RefreshCamera();
        BuildOutline();
    }

    private void Update()
    {
        RefreshCamera();

        if (viewCamera == null)
            return;

        Ray ray = viewCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        PrototypeBoxTargeting target = null;

        if (Physics.Raycast(ray, out RaycastHit hit, TargetDistance))
            target = hit.collider.GetComponent<PrototypeBoxTargeting>();

        if (highlightedBox != target)
        {
            if (highlightedBox != null)
                highlightedBox.SetHighlighted(false);

            highlightedBox = target;

            if (highlightedBox != null)
                highlightedBox.SetHighlighted(true);
        }

        if (isHighlighted)
            UpdateOutlinePositions();
    }

    private void RefreshCamera()
    {
        if (viewCamera != null && viewCamera.isActiveAndEnabled)
            return;

        viewCamera = Camera.main;
        if (viewCamera == null)
            viewCamera = FindFirstObjectByType<Camera>();
    }

    private void OnGUI()
    {
        const float size = 4f;
        float x = (Screen.width - size) * 0.5f;
        float y = (Screen.height - size) * 0.5f;
        Color previous = GUI.color;
        GUI.color = Color.white;
        GUI.DrawTexture(new Rect(x, y, size, size), Texture2D.whiteTexture);
        GUI.color = previous;
    }

    private void BuildOutline()
    {
        lineMaterial = new Material(Shader.Find("Sprites/Default"));
        lineMaterial.color = OutlineColor;
        edges = new LineRenderer[EdgeCorners.GetLength(0)];

        for (int i = 0; i < edges.Length; i++)
        {
            GameObject edgeObject = new GameObject("Blue Selection Edge " + i);
            edgeObject.transform.SetParent(transform, false);
            LineRenderer line = edgeObject.AddComponent<LineRenderer>();
            line.useWorldSpace = true;
            line.positionCount = 2;
            line.startWidth = OutlineWidth;
            line.endWidth = OutlineWidth;
            line.material = lineMaterial;
            line.startColor = OutlineColor;
            line.endColor = OutlineColor;
            line.enabled = false;
            edges[i] = line;
        }
    }

    private void SetHighlighted(bool value)
    {
        isHighlighted = value;
        if (edges == null)
            return;

        foreach (LineRenderer edge in edges)
            edge.enabled = value;

        if (value)
            UpdateOutlinePositions();
    }

    private void UpdateOutlinePositions()
    {
        BoxCollider box = GetComponent<BoxCollider>();
        if (box == null)
            return;

        Bounds b = box.bounds;
        Vector3 min = b.min;
        Vector3 max = b.max;
        Vector3[] corners =
        {
            new Vector3(min.x,min.y,min.z), new Vector3(max.x,min.y,min.z),
            new Vector3(min.x,max.y,min.z), new Vector3(max.x,max.y,min.z),
            new Vector3(min.x,min.y,max.z), new Vector3(max.x,min.y,max.z),
            new Vector3(min.x,max.y,max.z), new Vector3(max.x,max.y,max.z)
        };

        for (int i = 0; i < edges.Length; i++)
        {
            edges[i].SetPosition(0, corners[EdgeCorners[i, 0]]);
            edges[i].SetPosition(1, corners[EdgeCorners[i, 1]]);
        }
    }

    private void OnDestroy()
    {
        if (highlightedBox == this)
            highlightedBox = null;

        if (lineMaterial != null)
            Destroy(lineMaterial);
    }
}