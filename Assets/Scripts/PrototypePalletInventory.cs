using System.Collections;
using UnityEngine;

/// <summary>
/// Holds 28 wheels in seven visible layers, four wheels per layer.
/// The pallet becomes shorter after each completed layer and respawns after it is emptied.
/// </summary>
[RequireComponent(typeof(BoxCollider))]
public sealed class PrototypePalletInventory : MonoBehaviour
{
    private const int WheelsPerLayer = 4;
    private const int LayerCount = 7;
    private const int TotalWheels = WheelsPerLayer * LayerCount;
    private const float RespawnDelay = 10f;

    private float originalHeight;
    private float bottomY;
    private Vector3 originalPosition;
    private Vector3 originalScale;
    private Quaternion originalRotation;
    private int wheelsTaken;

    public int WheelsRemaining => TotalWheels - wheelsTaken;

    private void Awake()
    {
        originalHeight = transform.localScale.y;
        originalScale = transform.localScale;
        originalPosition = transform.position;
        originalRotation = transform.rotation;
        bottomY = transform.position.y - originalHeight * 0.5f;
    }

    public bool TryTakeWheel()
    {
        if (wheelsTaken >= TotalWheels)
            return false;

        wheelsTaken++;

        if (wheelsTaken >= TotalWheels)
        {
            // Restore the pallet's original full-height transform, not its depleted transform.
            Vector3 respawnPosition = originalPosition;
            Vector3 respawnScale = originalScale;
            Quaternion respawnRotation = originalRotation;
            string palletName = gameObject.name;

            Debug.Log("Zavod: pallet is empty. A new pallet will appear in 10 seconds.");
            GameObject timerObject = new GameObject("Pallet Respawn Timer");
            PrototypePalletRespawner respawner = timerObject.AddComponent<PrototypePalletRespawner>();
            respawner.Schedule(palletName, respawnPosition, respawnScale, respawnRotation);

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

/// <summary>
/// Keeps the respawn timer alive after the empty pallet is destroyed.
/// </summary>
public sealed class PrototypePalletRespawner : MonoBehaviour
{
    public void Schedule(string palletName, Vector3 position, Vector3 scale, Quaternion rotation)
    {
        StartCoroutine(RespawnAfterDelay(palletName, position, scale, rotation));
    }

    private IEnumerator RespawnAfterDelay(string palletName, Vector3 position, Vector3 scale, Quaternion rotation)
    {
        yield return new WaitForSeconds(10f);

        GameObject pallet = GameObject.CreatePrimitive(PrimitiveType.Cube);
        pallet.name = palletName;
        pallet.transform.position = position;
        pallet.transform.rotation = rotation;
        pallet.transform.localScale = scale;

        Renderer palletRenderer = pallet.GetComponent<Renderer>();
        if (palletRenderer != null)
        {
            Material material = palletRenderer.material;
            material.color = Color.black;
            if (material.HasProperty("_BaseColor"))
                material.SetColor("_BaseColor", Color.black);
            if (material.HasProperty("_Color"))
                material.SetColor("_Color", Color.black);
        }

        pallet.AddComponent<PrototypeBoxTargeting>();
        pallet.AddComponent<PrototypePalletInventory>();

        Debug.Log("Zavod: replacement pallet spawned with 28 wheels.");
        Destroy(gameObject);
    }
}