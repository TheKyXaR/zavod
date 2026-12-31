using System.Collections;
using UnityEngine;

/// <summary>
/// Machine cycle: blue when ready, light blue while processing, green when complete,
/// and red when the wheel reaches its fourth machine cycle and becomes defective.
/// </summary>
[RequireComponent(typeof(Renderer))]
public sealed class PrototypeMachine : MonoBehaviour
{
    private static readonly Color ReadyColor = new Color(0.12f, 0.35f, 0.9f, 1f);
    private static readonly Color WorkingColor = new Color(0.35f, 0.82f, 1f, 1f);
    private static readonly Color CompleteColor = new Color(0.2f, 0.8f, 0.25f, 1f);
    private static readonly Color DefectColor = new Color(0.9f, 0.05f, 0.05f, 1f);
    private const float WorkDuration = 3f;

    private Renderer machineRenderer;
    private bool isWorking;
    private bool isComplete;
    private bool isDefective;
    private int machineAttempts;

    public bool IsWorking => isWorking;
    public bool IsComplete => isComplete;
    public bool IsDefective => isDefective;
    public int MachineAttempts => machineAttempts;
    public bool CanAcceptWheel => !isWorking && !isComplete;

    private void Awake()
    {
        machineRenderer = GetComponent<Renderer>();
        ApplyColor(ReadyColor);
    }

    public void StartWork(int attempts)
    {
        if (!CanAcceptWheel)
            return;

        machineAttempts = Mathf.Max(0, attempts);
        isDefective = machineAttempts >= 4;
        StartCoroutine(WorkCycle());
    }

    private IEnumerator WorkCycle()
    {
        isWorking = true;
        ApplyColor(WorkingColor);
        yield return new WaitForSeconds(WorkDuration);
        isWorking = false;
        isComplete = true;

        if (isDefective)
        {
            ApplyColor(DefectColor);
            Debug.Log("Zavod: this wheel became defective on its fourth CNC attempt.");
        }
        else
        {
            ApplyColor(CompleteColor);
            Debug.Log("Zavod: machine cycle completed after 3 seconds.");
        }
    }

    public void TakeProcessedWheel()
    {
        if (!isComplete)
            return;

        isComplete = false;
        isWorking = false;
        ApplyColor(ReadyColor);
        Debug.Log("Zavod: wheel removed. Machine is ready again.");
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