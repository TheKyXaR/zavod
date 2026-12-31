using System.Collections;
using UnityEngine;

/// <summary>
/// CNC machine: blue = empty, cyan = loaded, green = processing,
/// blinking green = completed, red = defective.
/// </summary>
public sealed class PrototypeMachine : MonoBehaviour
{
    private static readonly Color EmptyColor = new Color(0.12f, 0.35f, 0.9f, 1f);
    private static readonly Color LoadedColor = new Color(0.25f, 0.8f, 1f, 1f);
    private static readonly Color WorkingColor = new Color(0.1f, 0.75f, 0.25f, 1f);
    private static readonly Color CompleteColor = new Color(0.2f, 1f, 0.2f, 1f);
    private static readonly Color DefectColor = new Color(0.9f, 0.05f, 0.05f, 1f);
    private const float WorkDuration = 3f;

    private Renderer[] machineRenderers;
    private bool hasWheel;
    private bool isWorking;
    private bool isComplete;
    private bool isDefective;
    private bool wheelWasAlreadyDefective;
    private int machineAttempts;
    private string wheelType = "212";
    private string configuredWheelType = "212";
    private string kokile = "К1";
    private string configuredKokile = "К1";
    private Coroutine blinkRoutine;

    public bool HasWheel => hasWheel;
    public bool IsWorking => isWorking;
    public bool IsComplete => isComplete;
    public bool IsDefective => isDefective;
    public int MachineAttempts => machineAttempts;
    public string WheelType => wheelType;
    public string ConfiguredWheelType => configuredWheelType;
    public string Kokile => kokile;
    public string ConfiguredKokile => configuredKokile;
    public bool CanAcceptWheel => !hasWheel && !isWorking && !isComplete;
    public bool CanConfigureSettings => !isWorking && !isComplete;

    private void Awake()
    {
        machineRenderers = GetComponentsInChildren<Renderer>(true);
        ApplyColor(EmptyColor);
    }

    public void SetConfiguredWheelType(string type)
    {
        if (!CanConfigureSettings || !WheelTypeUtility.IsValid(type)) return;
        configuredWheelType = type;
    }

    public void SetConfiguredKokile(string value)
    {
        if (!CanConfigureSettings || !WheelTypeUtility.IsValidKokile(value)) return;
        configuredKokile = value;
    }

    public bool LoadWheel(int attempts, string incomingWheelType, string incomingKokile, bool alreadyDefective)
    {
        if (!CanAcceptWheel) return false;

        machineAttempts = Mathf.Max(0, attempts);
        wheelType = WheelTypeUtility.IsValid(incomingWheelType) ? incomingWheelType : "212";
        kokile = WheelTypeUtility.IsValidKokile(incomingKokile) ? incomingKokile : "К1";
        wheelWasAlreadyDefective = alreadyDefective;
        isDefective = alreadyDefective;
        hasWheel = true;
        ApplyColor(LoadedColor);
        return true;
    }

    public bool StartLoadedWork()
    {
        if (!hasWheel || isWorking || isComplete) return false;

        bool wrongType = wheelType != configuredWheelType;
        bool wrongKokile = kokile != configuredKokile;
        isDefective = wheelWasAlreadyDefective || machineAttempts >= 4 || wrongType || wrongKokile;

        if (wrongType || wrongKokile)
            Debug.LogWarning("Zavod: mismatch at start. Expected " + configuredWheelType + " / " +
                configuredKokile + ", received " + wheelType + " / " + kokile + ".");

        StartCoroutine(WorkCycle());
        return true;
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
            blinkRoutine = StartCoroutine(BlinkComplete());
            Debug.Log("Zavod: wheel " + wheelType + " processing completed.");
        }
    }

    private IEnumerator BlinkComplete()
    {
        while (isComplete && !isDefective)
        {
            ApplyColor(CompleteColor);
            yield return new WaitForSeconds(0.45f);
            ApplyColor(EmptyColor);
            yield return new WaitForSeconds(0.45f);
        }
    }

    public void TakeProcessedWheel()
    {
        if (!isComplete) return;
        if (blinkRoutine != null) StopCoroutine(blinkRoutine);
        blinkRoutine = null;
        hasWheel = false;
        isComplete = false;
        isWorking = false;
        isDefective = false;
        wheelWasAlreadyDefective = false;
        machineAttempts = 0;
        wheelType = "212";
        kokile = "К1";
        ApplyColor(EmptyColor);
    }

    private void ApplyColor(Color color)
    {
        if (machineRenderers == null || machineRenderers.Length == 0)
            machineRenderers = GetComponentsInChildren<Renderer>(true);

        for (int i = 0; i < machineRenderers.Length; i++)
        {
            Renderer target = machineRenderers[i];
            if (target == null) continue;
            Material material = target.material;
            material.color = color;
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
            if (material.HasProperty("_Color")) material.SetColor("_Color", color);
        }
    }
}