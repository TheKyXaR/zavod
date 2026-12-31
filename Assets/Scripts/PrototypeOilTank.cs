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
        oilLevelVisual.localScale = new Vector3(0.1f, 0.72f * fraction, 0.035f);
        oilLevelVisual.localPosition = new Vector3(0f, -0.36f + 0.36f * fraction, 0.505f);
        Renderer renderer = oilLevelVisual.GetComponent<Renderer>();
        if (renderer != null)
        {
            Color oilColor = fraction > 0.25f
                ? new Color(0.85f, 0.55f, 0.08f)
                : new Color(0.85f, 0.12f, 0.05f);
            renderer.material.color = oilColor;
        }
    }
}