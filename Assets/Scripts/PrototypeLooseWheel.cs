using UnityEngine;

/// <summary>
/// Marks a wheel temporarily placed on the floor so it can be picked up again.
/// </summary>
public sealed class PrototypeLooseWheel : MonoBehaviour
{
    public bool IsProcessed { get; private set; }
    public bool IsDefective { get; private set; }
    public int MachineAttempts { get; private set; }
    public string WheelType { get; private set; } = "Volvo|212";
    public string Kokile { get; private set; } = "К1";

    public void Initialize(bool processed, bool defective, int machineAttempts = 0, string wheelType = "Volvo|212", string kokile = "К1")
    {
        IsProcessed = processed;
        IsDefective = defective;
        MachineAttempts = Mathf.Max(0, machineAttempts);
        WheelType = WheelTypeUtility.IsValid(wheelType) ? wheelType : "Volvo|212";
        Kokile = WheelTypeUtility.IsValidKokile(kokile) ? kokile : "К1";
    }

    public void PickUp(Transform hand, Vector3 localPosition, Quaternion localRotation)
    {
        if (hand == null)
            return;

        transform.SetParent(hand, false);
        transform.localPosition = localPosition;
        transform.localRotation = localRotation;

        Collider wheelCollider = GetComponent<Collider>();
        if (wheelCollider != null)
            Destroy(wheelCollider);

        Destroy(this);
    }
}
