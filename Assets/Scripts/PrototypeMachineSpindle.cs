using UnityEngine;

public sealed class PrototypeMachineSpindle : MonoBehaviour
{
    public PrototypeMachine Machine { get; private set; }

    public void Initialize(PrototypeMachine machine)
    {
        Machine = machine;
    }
}