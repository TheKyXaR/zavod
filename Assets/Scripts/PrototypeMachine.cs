using System.Collections;
using UnityEngine;

/// <summary>
/// Prototype machine cycle: blue while ready, light blue while processing,
/// and green when the three-second cycle is complete.
/// </summary>
[RequireComponent(typeof(Renderer))]
public sealed class PrototypeMachine : MonoBehaviour
{
    private static readonly Color ReadyColor = new Color(0.12f, 0.35f, 0.9f, 1f);
    private static readonly Color WorkingColor = new Color(0.35f, 0.82f, 1f, 1f);
    private static readonly Color CompleteColor = new Color(0.2f, 0.8f, 0.25f, 1f);
    private const float WorkDuration = 3f;

    private Renderer machineRenderer;
    private bool isWorking;
    private bool isComplete;

    public bool IsWorking => isWorking;
    public bool IsComplete => isComplete;

    private void Awake()
    {
        machineRenderer = GetComponent<Renderer>();
        ApplyColor(ReadyColor);
    }

    public void StartWork()
    {
        if (isWorking || isComplete)
            return;

        StartCoroutine(WorkCycle());
    }

    private IEnumerator WorkCycle()
    {
        isWorking = true;
        ApplyColor(WorkingColor);
        yield return new WaitForSeconds(WorkDuration);
        isWorking = false;
        isComplete = true;
        ApplyColor(CompleteColor);
        Debug.Log("Zavod: machine cycle completed after 3 seconds.");
    }

    private void ApplyColor(Color color)
    {
        if (machineRenderer == null)
            machineRenderer = GetComponent<Renderer>();

        if (machineRenderer == null)
            return;

        Material material = machineRenderer.material;
        material.color = color;
        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color"))
            material.SetColor("_Color", color);
    }
}
