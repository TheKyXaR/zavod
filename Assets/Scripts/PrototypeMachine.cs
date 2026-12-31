using System.Collections;
using UnityEngine;

public sealed class PrototypeMachine : MonoBehaviour
{
    private static readonly Color EmptyColor = new Color(0.12f, 0.35f, 0.9f, 1f);
    private static readonly Color LoadedColor = new Color(0.25f, 0.8f, 1f, 1f);
    private static readonly Color WorkingColor = new Color(0.1f, 0.75f, 0.25f, 1f);
    private static readonly Color CompleteColor = new Color(0.2f, 1f, 0.2f, 1f);
    private static readonly Color DefectColor = new Color(0.9f, 0.05f, 0.05f, 1f);
    private const float WorkDuration = 20f;

    private Renderer[] machineRenderers;
    private PrototypeMachineDoor machineDoor;
    private bool hasWheel, isWorking, isComplete, isDefective, wheelWasAlreadyDefective;
    private int machineAttempts;
    private string wheelType = "212", configuredWheelType = "212";
    private string kokile = "К1", configuredKokile = "К1";
    private Coroutine blinkRoutine;
    private GameObject mountedWheelVisual;
    private bool mountedWheelWasProcessed;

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
    public bool IsDoorOpen
    {
        get
        {
            if (machineDoor == null) machineDoor = GetComponent<PrototypeMachineDoor>();
            return machineDoor != null && machineDoor.IsOpen;
        }
    }

    private void Awake()
    {
        machineRenderers = GetComponentsInChildren<Renderer>(true);
        machineDoor = GetComponent<PrototypeMachineDoor>();
        ApplyColor(EmptyColor);
    }

    public void SetConfiguredWheelType(string type)
    {
        if (CanConfigureSettings && WheelTypeUtility.IsValid(type)) configuredWheelType = type;
    }

    public void SetConfiguredKokile(string value)
    {
        if (CanConfigureSettings && WheelTypeUtility.IsValidKokile(value)) configuredKokile = value;
    }

    public bool LoadWheel(int attempts, string incomingWheelType, string incomingKokile, bool alreadyDefective, bool alreadyProcessed)
    {
        if (!CanAcceptWheel) return false;
        machineAttempts = Mathf.Max(0, attempts);
        wheelType = WheelTypeUtility.IsValid(incomingWheelType) ? incomingWheelType : "212";
        kokile = WheelTypeUtility.IsValidKokile(incomingKokile) ? incomingKokile : "К1";
        wheelWasAlreadyDefective = alreadyDefective;
        isDefective = alreadyDefective;
        mountedWheelWasProcessed = alreadyProcessed;
        hasWheel = true;
        ApplyColor(LoadedColor);
        return true;
    }

    public void SetMountedWheelVisual(GameObject visual)
    {
        mountedWheelVisual = visual;
    }

    public GameObject DetachMountedWheelVisual()
    {
        GameObject visual = mountedWheelVisual;
        mountedWheelVisual = null;
        return visual;
    }

    public void BeginStartHold()
    {
        if (!hasWheel || isWorking || isComplete) return;
        if (machineDoor == null) machineDoor = GetComponent<PrototypeMachineDoor>();
        if (machineDoor != null) machineDoor.Close(3f);
    }

    public void CancelStartHold()
    {
        if (isWorking || isComplete) return;
        if (machineDoor == null) machineDoor = GetComponent<PrototypeMachineDoor>();
        if (machineDoor != null) machineDoor.Open();
    }

    public bool StartLoadedWork()
    {
        if (!hasWheel || isWorking || isComplete) return false;
        if (machineDoor == null) machineDoor = GetComponent<PrototypeMachineDoor>();
        bool wrongType = wheelType != configuredWheelType;
        bool wrongKokile = kokile != configuredKokile;
        isDefective = wheelWasAlreadyDefective || machineAttempts >= 4 || wrongType || wrongKokile;
        if (wrongType || wrongKokile)
            Debug.LogWarning("Zavod: mismatch. Expected " + configuredWheelType + " / " +
                configuredKokile + ", received " + wheelType + " / " + kokile + ".");
        StartCoroutine(WorkCycle());
        return true;
    }

    private IEnumerator WorkCycle()
    {
        isWorking = true;
        ApplyColor(WorkingColor);
        // The door has already closed during the 3-second start-button hold.
        yield return new WaitForSeconds(WorkDuration);

        if (machineDoor != null)
            yield return machineDoor.OpenAndWait();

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

    public bool TakeLoadedWheel(out int attempts, out string type, out string kokileValue,
        out bool defective, out bool processed)
    {
        attempts = machineAttempts;
        type = wheelType;
        kokileValue = kokile;
        defective = isDefective || wheelWasAlreadyDefective;
        processed = mountedWheelWasProcessed;

        if (!hasWheel || isWorking || isComplete || !IsDoorOpen)
            return false;

        // Keep mountedWheelVisual assigned until the player detaches the existing wheel object.
        hasWheel = false;
        isDefective = false;
        wheelWasAlreadyDefective = false;
        mountedWheelWasProcessed = false;
        machineAttempts = 0;
        wheelType = "212";
        kokile = "К1";
        ApplyColor(EmptyColor);
        return true;
    }

    public void TakeProcessedWheel()
    {
        if (!isComplete) return;
        if (blinkRoutine != null) StopCoroutine(blinkRoutine);
        blinkRoutine = null;
        if (mountedWheelVisual != null) Destroy(mountedWheelVisual);
        mountedWheelVisual = null;
        mountedWheelWasProcessed = false;
        hasWheel = isComplete = isWorking = isDefective = wheelWasAlreadyDefective = false;
        machineAttempts = 0;
        wheelType = "212";
        kokile = "К1";
        ApplyColor(EmptyColor);
    }

    private void ApplyColor(Color color)
    {
        if (machineRenderers == null || machineRenderers.Length == 0)
            machineRenderers = GetComponentsInChildren<Renderer>(true);
        foreach (Renderer target in machineRenderers)
        {
            if (target == null) continue;
            Material material = target.material;
            material.color = color;
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
            if (material.HasProperty("_Color")) material.SetColor("_Color", color);
        }
    }
}