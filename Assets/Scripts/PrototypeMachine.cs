using System.Collections;
using UnityEngine;

/// <summary>
/// CNC machine with a configurable accepted wheel type.
/// A mismatched wheel or a wheel reaching its fourth CNC attempt becomes defective.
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
    private string wheelType = "212";
    private string configuredWheelType = "212";

    public bool IsWorking => isWorking;
    public bool IsComplete => isComplete;
    public bool IsDefective => isDefective;
    public int MachineAttempts => machineAttempts;
    public string WheelType => wheelType;
    public string ConfiguredWheelType => configuredWheelType;
    public bool CanAcceptWheel => !isWorking && !isComplete;

    private void Awake()
    {
        machineRenderer = GetComponent<Renderer>();
        ApplyColor(ReadyColor);
    }

    public void SetConfiguredWheelType(string type)
    {
        if (!CanAcceptWheel || !WheelTypeUtility.IsValid(type))
            return;

        configuredWheelType = type;
        Debug.Log("Zavod: machine " + gameObject.name + " configured for wheel type " + configuredWheelType + ".");
    }

    public void StartWork(int attempts, string incomingWheelType, bool alreadyDefective)
    {
        if (!CanAcceptWheel)
            return;

        machineAttempts = Mathf.Max(0, attempts);
        wheelType = WheelTypeUtility.IsValid(incomingWheelType) ? incomingWheelType : "212";
        bool wrongType = wheelType != configuredWheelType;
        isDefective = alreadyDefective || machineAttempts >= 4 || wrongType;

        if (wrongType)
            Debug.LogWarning("Zavod: type mismatch. Machine expects " + configuredWheelType +
                ", received " + wheelType + ". Wheel marked defective.");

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
            Debug.Log("Zavod: wheel " + wheelType + " became defective.");
        }
        else
        {
            ApplyColor(CompleteColor);
            Debug.Log("Zavod: wheel " + wheelType + " machine cycle completed after 3 seconds.");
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
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color")) material.SetColor("_Color", color);
    }
}