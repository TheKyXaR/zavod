using UnityEngine;

public sealed class PrototypeOilTank : MonoBehaviour
{
    private const float Capacity = 100f;
    private const float OilPerWheel = 5f;
    private float oilAmount = Capacity;
    private Transform oilLevelVisual;

    public bool HasOil => oilAmount > 0f;
    public float OilPercent => oilAmount / Capacity * 100f;

    private void Awake()
    {
        oilLevelVisual = transform.Find("Oil Level");
        UpdateVisual();
    }

    public void ConsumeForWheel()
    {
        oilAmount = Mathf.Max(0f, oilAmount - OilPerWheel);
        UpdateVisual();
    }

    public bool Refill()
    {
        if (oilAmount >= Capacity) return false;
        oilAmount = Capacity;
        UpdateVisual();
        return true;
    }

    private void UpdateVisual()
    {
        if (oilLevelVisual == null)
            oilLevelVisual = transform.Find("Oil Level");
        if (oilLevelVisual == null) return;

        float fraction = Mathf.Clamp01(oilAmount / Capacity);
        // The tank parent is scaled (0.42, 0.62, 0.42), so use local-space
        // dimensions that place the gauge on the cylinder's front surface.
        oilLevelVisual.localScale = new Vector3(0.22f, 1.65f * fraction, 0.035f);
        oilLevelVisual.localPosition = new Vector3(0f, -0.825f + 0.825f * fraction, 1.02f);
        Renderer renderer = oilLevelVisual.GetComponent<Renderer>();
        if (renderer != null)
        {
            Color oilColor = fraction > 0.25f
                ? new Color(0.95f, 0.58f, 0.08f)
                : new Color(0.9f, 0.12f, 0.05f);
            Material material = renderer.material;
            material.color = oilColor;
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", oilColor);
            if (material.HasProperty("_Color")) material.SetColor("_Color", oilColor);
        }
    }
}