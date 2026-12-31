using UnityEngine;

/// <summary>
/// Interaction target for the three-second press-and-hold machine start action.
/// </summary>
public sealed class PrototypeMachineStartButton : MonoBehaviour
{
    public PrototypeMachine Machine { get; private set; }

    private void Awake()
    {
        Machine = GetComponentInParent<PrototypeMachine>();
    }
}
