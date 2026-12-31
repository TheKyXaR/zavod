using UnityEngine;

public static class WheelTypeUtility
{
    private static readonly string[] Vendors = { "Volvo", "VW", "Skoda", "BMW", "Audi", "LandRover" };
    private static readonly string[] KokileTypes = { "К1", "К2", "К3", "К4" };

    public static string[] GetAllVendors() => (string[])Vendors.Clone();

    public static string[] GetModels(string vendor)
    {
        switch (vendor)
        {
            case "Volvo": return new[] { "212", "213", "628", "627", "267", "367" };
            case "VW": return new[] { "D", "C", "2kfD", "K", "T" };
            case "Skoda": return new[] { "F", "3p0F", "AE", "BA", "BE", "AF" };
            case "BMW": return new[] { "303", "286", "E3", "E4", "E5", "E7" };
            case "Audi": return new[] { "AD", "Q", "H", "J" };
            case "LandRover": return new[] { "BA", "BC", "BB" };
            default: return new string[0];
        }
    }

    public static bool IsValidVendor(string vendor)
    {
        for (int i = 0; i < Vendors.Length; i++)
            if (Vendors[i] == vendor) return true;
        return false;
    }

    public static bool IsValidModel(string vendor, string model)
    {
        string[] models = GetModels(vendor);
        for (int i = 0; i < models.Length; i++)
            if (models[i] == model) return true;
        return false;
    }

    public static string MakeWheelId(string vendor, string model) => vendor + "|" + model;

    public static bool TryParseWheelId(string id, out string vendor, out string model)
    {
        vendor = "";
        model = id ?? "";
        if (string.IsNullOrEmpty(id)) return false;
        int separator = id.IndexOf('|');
        if (separator < 0)
        {
            for (int i = 0; i < Vendors.Length; i++)
            {
                if (IsValidModel(Vendors[i], id))
                {
                    vendor = Vendors[i];
                    model = id;
                    return true;
                }
            }
            return false;
        }
        vendor = id.Substring(0, separator);
        model = id.Substring(separator + 1);
        return IsValidVendor(vendor) && IsValidModel(vendor, model);
    }

    public static string GetDisplayName(string id)
    {
        return TryParseWheelId(id, out string vendor, out string model) && vendor.Length > 0
            ? vendor + " " + model : id;
    }

    private static bool IsLegacyModel(string model)
    {
        for (int i = 0; i < Vendors.Length; i++)
            if (IsValidModel(Vendors[i], model)) return true;
        return false;
    }

    public static string[] GetAllKokileTypes() => (string[])KokileTypes.Clone();
    public static string GetRandomKokile() => KokileTypes[Random.Range(0, KokileTypes.Length)];

    public static bool IsValidKokile(string kokile)
    {
        for (int i = 0; i < KokileTypes.Length; i++)
            if (KokileTypes[i] == kokile) return true;
        return false;
    }

    public static string[] GetAllTypes()
    {
        return GetModels("Volvo");
    }

    public static string GetRandomType()
    {
        string vendor = Vendors[Random.Range(0, Vendors.Length)];
        string[] models = GetModels(vendor);
        return MakeWheelId(vendor, models[Random.Range(0, models.Length)]);
    }

    public static bool IsValid(string type) => TryParseWheelId(type, out _, out _);

    public static TextMesh CreateLabel(Transform parent, string objectName, string text,
        Vector3 localPosition, Vector3 localEulerAngles, int fontSize, Color color, float localScale)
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

    public static void ConfigureDepthTest(TextMesh label, Color color)
    {
        if (label == null) return;
        Renderer labelRenderer = label.GetComponent<Renderer>();
        if (labelRenderer == null || label.font == null) return;
        Shader depthTestShader = Shader.Find("Zavod/WorldTextDepthTest");
        if (depthTestShader == null)
        {
            Debug.LogError("Zavod: WorldTextDepthTest shader was not found.");
            return;
        }
        Material material = new Material(depthTestShader);
        material.mainTexture = label.font.material.mainTexture;
        material.color = color;
        material.renderQueue = 3000;
        labelRenderer.material = material;
    }
}