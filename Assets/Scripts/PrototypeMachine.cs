using System.Collections;
using UnityEngine;

public sealed class PrototypeMachine : MonoBehaviour
{
    private const float WorkDuration = 20f;

    private PrototypeMachineDoor machineDoor;
    private bool hasWheel, isWorking, isComplete, isDefective, wheelWasAlreadyDefective;
    public string LastStartError { get; private set; } = "";
    private int machineAttempts;
    private string wheelType = "212", configuredWheelType = "212";
    private string kokile = "К1", configuredKokile = "К1";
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
        if (!hasWheel || isWorking || isComplete || IsChipBinFull) return;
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
        if (IsChipBinFull)
        {
            LastStartError = "Контейнер зі стружкою заповнений. Очистіть його лопатою.";
            return false;
        }

        PrototypeOilTank oilTank = FindOilTank();
        if (oilTank == null || !oilTank.HasOil)
        {
            LastStartError = "Недостатньо масла. Виберіть лійку у слоті 2 та заправте бачок.";
            return false;
        }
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
        PrototypeChipBin chipBin = FindChipBin();

        const int chipDropIntervals = 20;
        float interval = WorkDuration / chipDropIntervals;
        for (int i = 0; i < chipDropIntervals; i++)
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
        wheelType = "212";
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