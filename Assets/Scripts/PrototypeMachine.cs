using System.Collections;
using UnityEngine;

public sealed class PrototypeMachine : MonoBehaviour
{
    private const float WheelDiameterMm = 162.9f;
    private const int ChipDropIntervals = 20;
    private float programF = 0.2f;
    private float programS = 1600f;
    private float programN = 120f;
    private float lastCycleSeconds;

    private PrototypeMachineDoor machineDoor;
    private bool hasWheel, isWorking, isComplete, isDefective, wheelWasAlreadyDefective;
    public string LastStartError { get; private set; } = "";
    public float ProgramF => programF;
    public float ProgramS => programS;
    public float ProgramN => programN;
    public float CutterSpeedMmPerMinute => programF * programS * programN / 100f;
    public float EstimatedCycleSeconds => CutterSpeedMmPerMinute > 0f
        ? (Mathf.PI * WheelDiameterMm / CutterSpeedMmPerMinute) * 60f : 0f;
    public float LastCycleSeconds => lastCycleSeconds;
    private int machineAttempts;
    private string wheelType = "Volvo|212";
    private string configuredVendor = "Volvo", configuredModel = "212";
    private string kokile = "К1", configuredKokile = "К1";
    private GameObject mountedWheelVisual;
    private bool mountedWheelWasProcessed;

    public bool HasWheel => hasWheel;
    public bool IsWorking => isWorking;
    public bool IsComplete => isComplete;
    public bool IsDefective => isDefective;
    public int MachineAttempts => machineAttempts;
    public string WheelType => wheelType;
    public string ConfiguredWheelType => WheelTypeUtility.MakeWheelId(configuredVendor, configuredModel);
    public string ConfiguredVendor => configuredVendor;
    public string ConfiguredModel => configuredModel;
    public string Kokile => kokile;
    public string ConfiguredKokile => configuredKokile;
    public bool CanAcceptWheel => !hasWheel && !isWorking && !isComplete;
    public bool CanConfigureSettings => !isWorking && !isComplete;
    public bool HasChipBinAtMachine => FindChipBin() != null && FindChipBin().IsReturnedToMachine;
    public bool IsChipBinFull
    {
        get
        {
            PrototypeChipBin bin = FindChipBin();
            return bin != null && bin.IsFull;
        }
    }
    public bool IsDoorOpen
    {
        get
        {
            if (machineDoor == null) machineDoor = GetComponent<PrototypeMachineDoor>();
            return machineDoor != null && machineDoor.IsOpen;
        }
    }

    private PrototypeOilTank FindOilTank()
    {
        string tankName = gameObject.name == "Boundary North"
            ? "North Machine Oil Tank"
            : "South Machine Oil Tank";
        GameObject tankObject = GameObject.Find(tankName);
        return tankObject != null ? tankObject.GetComponent<PrototypeOilTank>() : null;
    }

    private PrototypeChipBin FindChipBin()
    {
        string binName = gameObject.name == "Boundary North"
            ? "North Machine Chip Bin"
            : "South Machine Chip Bin";
        GameObject binObject = GameObject.Find(binName);
        return binObject != null ? binObject.GetComponent<PrototypeChipBin>() : null;
    }

    private void Awake()
    {
        machineDoor = GetComponent<PrototypeMachineDoor>();
    }

    public void SetConfiguredVendor(string vendor)
    {
        if (!CanConfigureSettings || !WheelTypeUtility.IsValidVendor(vendor)) return;
        configuredVendor = vendor;
        string[] models = WheelTypeUtility.GetModels(vendor);
        configuredModel = models.Length > 0 ? models[0] : "";
    }

    public void SetConfiguredModel(string model)
    {
        if (CanConfigureSettings && WheelTypeUtility.IsValidModel(configuredVendor, model))
            configuredModel = model;
    }

    public void SetConfiguredWheelType(string type)
    {
        if (!CanConfigureSettings || !WheelTypeUtility.TryParseWheelId(type, out string vendor, out string model)) return;
        configuredVendor = vendor.Length > 0 ? vendor : "Volvo";
        configuredModel = model;
    }

    public void SetProgramF(float value)
    {
        if (CanConfigureSettings && value > 0f)
            programF = Mathf.Clamp(value, 0.001f, 100f);
    }

    public void SetProgramS(float value)
    {
        if (CanConfigureSettings && value > 0f)
            programS = Mathf.Clamp(value, 1f, 100000f);
    }

    public void SetProgramN(float value)
    {
        if (CanConfigureSettings)
            programN = Mathf.Clamp(value, 0f, 120f);
    }

    public void SetConfiguredKokile(string value)
    {
        if (CanConfigureSettings && WheelTypeUtility.IsValidKokile(value)) configuredKokile = value;
    }

    public bool LoadWheel(int attempts, string incomingWheelType, string incomingKokile, bool alreadyDefective, bool alreadyProcessed)
    {
        if (!CanAcceptWheel) return false;
        machineAttempts = Mathf.Max(0, attempts);
        wheelType = WheelTypeUtility.IsValid(incomingWheelType) ? incomingWheelType : "Volvo|212";
        kokile = WheelTypeUtility.IsValidKokile(incomingKokile) ? incomingKokile : "К1";
        wheelWasAlreadyDefective = alreadyDefective;
        isDefective = alreadyDefective;
        mountedWheelWasProcessed = alreadyProcessed;
        hasWheel = true;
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
        if (!hasWheel || isWorking || isComplete || !HasChipBinAtMachine || IsChipBinFull || CutterSpeedMmPerMinute <= 0f) return;
        PrototypeOilTank oilTank = FindOilTank();
        if (oilTank == null || !oilTank.HasOil) return;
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
        LastStartError = "";
        if (!hasWheel || isWorking || isComplete)
        {
            LastStartError = "Неможливо запустити: перевірте стан машини та наявність колеса.";
            return false;
        }
        if (!HasChipBinAtMachine)
        {
            LastStartError = "Контейнер зі стружкою відсутній під машиною. Перемістіть його на 5 метрів, щоб викликати навантажувач.";
            return false;
        }
        if (CutterSpeedMmPerMinute <= 0f)
        {
            LastStartError = "Швидкість різця дорівнює нулю. Перевірте параметр N у програмі.";
            return false;
        }
        if (IsChipBinFull)
        {
            LastStartError = "Контейнер зі стружкою заповнений. Відсуньте його на 5 метрів, щоб викликати навантажувач.";
            return false;
        }

        PrototypeOilTank oilTank = FindOilTank();
        if (oilTank == null || !oilTank.HasOil)
        {
            LastStartError = "Недостатньо масла. Виберіть лійку у слоті 2 та заправте бачок.";
            return false;
        }
        if (machineDoor == null) machineDoor = GetComponent<PrototypeMachineDoor>();
        bool wrongType = !WheelTypeUtility.TryParseWheelId(wheelType, out string incomingVendor, out string incomingModel) ||
            incomingVendor != configuredVendor || incomingModel != configuredModel;
        bool wrongKokile = kokile != configuredKokile;
        isDefective = wheelWasAlreadyDefective || machineAttempts >= 4 || wrongType || wrongKokile;
        if (wrongType || wrongKokile)
            Debug.LogWarning("Zavod: mismatch. Expected " + configuredVendor + " " + configuredModel + " / " +
                configuredKokile + ", received " + wheelType + " / " + kokile + ".");
        StartCoroutine(WorkCycle());
        return true;
    }

    private float cycleStartedAt;

    private IEnumerator WorkCycle()
    {
        isWorking = true;
        cycleStartedAt = Time.time;
        PrototypeChipBin chipBin = FindChipBin();

        float cycleDuration = EstimatedCycleSeconds;
        float interval = cycleDuration / ChipDropIntervals;
        for (int i = 0; i < ChipDropIntervals; i++)
        {
            yield return new WaitForSeconds(interval);
            if (chipBin != null)
                chipBin.AddChips(Random.Range(2, 5));
        }

        if (machineDoor != null)
            yield return machineDoor.OpenAndWait();

        PrototypeOilTank oilTank = FindOilTank();
        if (oilTank != null)
            oilTank.ConsumeForWheel();

        lastCycleSeconds = Time.time - cycleStartedAt;
        isWorking = false;
        isComplete = true;
        if (isDefective)
            Debug.Log("Zavod: wheel " + wheelType + " became defective.");
        else
            Debug.Log("Zavod: wheel " + wheelType + " processing completed.");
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

        hasWheel = false;
        isDefective = false;
        wheelWasAlreadyDefective = false;
        mountedWheelWasProcessed = false;
        machineAttempts = 0;
        wheelType = "Volvo|212";
        kokile = "К1";
        return true;
    }

    public void TakeProcessedWheel()
    {
        if (!isComplete) return;
        if (mountedWheelVisual != null) Destroy(mountedWheelVisual);
        mountedWheelVisual = null;
        mountedWheelWasProcessed = false;
        hasWheel = isComplete = isWorking = isDefective = wheelWasAlreadyDefective = false;
        machineAttempts = 0;
        wheelType = "212";
        kokile = "К1";
    }
}