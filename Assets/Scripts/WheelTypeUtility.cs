using UnityEngine;

/// <summary>
/// Central list and helpers for wheel type identifiers.
/// Add future wheel types here without changing the gameplay flow.
/// </summary>
public static class WheelTypeUtility
{
    private static readonly string[] Types = { "212", "213", "628", "627", "367", "267" };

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
        return label;
    }
}