using UnityEngine;

/// <summary>
/// Simple prototype machine state: installing a wheel changes the machine to a
/// light-blue working state.
/// </summary>
[RequireComponent(typeof(Renderer))]
public sealed class PrototypeMachine : MonoBehaviour
{
    private static readonly Color WorkingColor = new Color(0.35f, 0.82f, 1f, 1f);
    private Renderer machineRenderer;

    public bool IsWorking { get; private set; }

    private void Awake()
    {
        machineRenderer = GetComponent<Renderer>();
    }

    public void StartWork()
    {
        if (IsWorking)
            return;

        IsWorking = true;
        if (machineRenderer == null)
            machineRenderer = GetComponent<Renderer>();

        if (machineRenderer != null)
        {
            Material material = machineRenderer.material;
            material.color = WorkingColor;
            if (material.HasProperty("_BaseColor"))
                material.SetColor("_BaseColor", WorkingColor);
            if (material.HasProperty("_Color"))
                material.SetColor("_Color", WorkingColor);
        }
    }
}
