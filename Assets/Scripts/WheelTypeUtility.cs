using UnityEngine;

/// <summary>
/// Central list and helpers for wheel type identifiers and depth-tested world labels.
/// </summary>
public static class WheelTypeUtility
{
    private static readonly string[] Types = { "212", "213", "628", "627", "367", "267" };
    private static readonly string[] KokileTypes = { "К1", "К2", "К3", "К4" };

    public static string[] GetAllKokileTypes()
    {
        return (string[])KokileTypes.Clone();
    }

    public static string GetRandomKokile()
    {
        return KokileTypes[Random.Range(0, KokileTypes.Length)];
    }

    public static bool IsValidKokile(string kokile)
    {
        if (string.IsNullOrEmpty(kokile)) return false;
        for (int i = 0; i < KokileTypes.Length; i++)
            if (KokileTypes[i] == kokile) return true;
        return false;
    }

    public static string[] GetAllTypes()
    {
        return (string[])Types.Clone();
    }

    public static string GetRandomType()
    {
        return Types[Random.Range(0, Types.Length)];
    }

    public static bool IsValid(string type)
    {
        if (string.IsNullOrEmpty(type)) return false;
        for (int i = 0; i < Types.Length; i++)
            if (Types[i] == type) return true;
        return false;
    }

    public static TextMesh CreateLabel(
        Transform parent, string objectName, string text,
        Vector3 localPosition, Vector3 localEulerAngles,
        int fontSize, Color color, float localScale)
    {
        GameObject labelObject = new GameObject(objectName);
        labelObject.transform.SetParent(parent, false);
        labelObject.transform.localPosition = localPosition;
        labelObject.transform.localRotation = Quaternion.Euler(localEulerAngles);
        labelObject.transform.localScale = Vector3.one * localScale;

        TextMesh label = labelObject.AddComponent<TextMesh>();
        label.text = text ?? string.Empty;
        label.anchor = TextAnchor.MiddleCenter;
        label.alignment = TextAlignment.Center;
        label.fontSize = fontSize;
        label.characterSize = 0.1f;
        label.color = color;
        label.richText = false;

        ConfigureDepthTest(label, color);
        return label;
    }

    /// <summary>
    /// Replaces the legacy always-on-top text shader with a transparent shader
    /// that still performs normal depth testing against opaque scene geometry.
    /// </summary>
    public static void ConfigureDepthTest(TextMesh label, Color color)
    {
        if (label == null) return;

        Renderer labelRenderer = label.GetComponent<Renderer>();
        if (labelRenderer == null || label.font == null) return;

        Shader depthTestShader = Shader.Find("Zavod/WorldTextDepthTest");
        if (depthTestShader == null)
        {
            Debug.LogError("Zavod: WorldTextDepthTest shader was not found. World labels cannot be rendered.");
            return;
        }

        Material material = new Material(depthTestShader);
        material.mainTexture = label.font.material.mainTexture;
        material.color = color;
        material.renderQueue = 3000;
        labelRenderer.material = material;
    }
}