using UnityEngine;

/// <summary>
/// Marks a wheel temporarily placed on the floor so it can be picked up again.
/// </summary>
public sealed class PrototypeLooseWheel : MonoBehaviour
{
    public bool IsProcessed { get; private set; }
    public bool IsDefective { get; private set; }
    public int MachineAttempts { get; private set; }

    public void Initialize(bool processed, bool defective, int machineAttempts = 0)
    {
        IsProcessed = processed;
        IsDefective = defective;
        MachineAttempts = Mathf.Max(0, machineAttempts);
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
