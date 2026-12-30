using UnityEngine;

/// <summary>
/// Holds 28 wheels in seven visible layers, four wheels per layer.
/// The pallet becomes shorter after each completed layer and is removed when empty.
/// </summary>
[RequireComponent(typeof(BoxCollider))]
public sealed class PrototypePalletInventory : MonoBehaviour
{
    private const int WheelsPerLayer = 4;
    private const int LayerCount = 7;
    private const int TotalWheels = WheelsPerLayer * LayerCount;

    private float originalHeight;
    private float bottomY;
    private int wheelsTaken;

    public int WheelsRemaining => TotalWheels - wheelsTaken;

    private void Awake()
    {
        originalHeight = transform.localScale.y;
        bottomY = transform.position.y - originalHeight * 0.5f;
    }

    public bool TryTakeWheel()
    {
        if (wheelsTaken >= TotalWheels)
            return false;

        wheelsTaken++;

        if (wheelsTaken >= TotalWheels)
        {
            Debug.Log("Zavod: pallet is empty and has been removed.");
            Destroy(gameObject);
            return true;
        }

        if (wheelsTaken % WheelsPerLayer == 0)
        {
            int completedLayers = wheelsTaken / WheelsPerLayer;
            float remainingHeight = originalHeight * (LayerCount - completedLayers) / LayerCount;

            Vector3 scale = transform.localScale;
            scale.y = remainingHeight;
            transform.localScale = scale;

            Vector3 position = transform.position;
            position.y = bottomY + remainingHeight * 0.5f;
            transform.position = position;

            Debug.Log("Zavod: pallet layer consumed. Wheels remaining: " + WheelsRemaining + ".");
        }

        return true;
    }
}
