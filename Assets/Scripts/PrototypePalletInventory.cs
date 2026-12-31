using System.Collections;
using UnityEngine;

/// <summary>
/// Holds 28 wheels of one randomly assigned type in seven visible layers.
/// The pallet keeps its type when it respawns.
/// </summary>
[RequireComponent(typeof(BoxCollider))]
public sealed class PrototypePalletInventory : MonoBehaviour
{
    private const int WheelsPerLayer = 4;
    private const int LayerCount = 7;
    private const int TotalWheels = WheelsPerLayer * LayerCount;

    private float originalHeight;
    private float bottomY;
    private Vector3 originalPosition;
    private Vector3 originalScale;
    private Quaternion originalRotation;
    private int wheelsTaken;
    private string wheelType;

    public int WheelsRemaining => TotalWheels - wheelsTaken;
    public string WheelType => wheelType;

    private void Awake()
    {
        originalHeight = transform.localScale.y;
        originalScale = transform.localScale;
        originalPosition = transform.position;
        originalRotation = transform.rotation;
        bottomY = transform.position.y - originalHeight * 0.5f;

        if (!WheelTypeUtility.IsValid(wheelType))
            wheelType = WheelTypeUtility.GetRandomType();
    }

    private void Start()
    {
        EnsureTypeLabel();
        Debug.Log("Zavod: " + gameObject.name + " assigned wheel type " + wheelType + ".");
    }

    public void SetWheelType(string type)
    {
        wheelType = WheelTypeUtility.IsValid(type) ? type : WheelTypeUtility.GetRandomType();
        EnsureTypeLabel();
    }

    public bool TryTakeWheel()
    {
        return TryTakeWheel(out _);
    }

    public bool TryTakeWheel(out string takenWheelType)
    {
        return TryTakeWheel(out takenWheelType, out _);
    }

    public bool TryTakeWheel(out string takenWheelType, out string takenKokile)
    {
        takenWheelType = wheelType;
        takenKokile = WheelTypeUtility.GetRandomKokile();
        if (wheelsTaken >= TotalWheels)
            return false;

        wheelsTaken++;

        if (wheelsTaken >= TotalWheels)
        {
            GameObject timerObject = new GameObject("Pallet Respawn Timer");
            PrototypePalletRespawner respawner = timerObject.AddComponent<PrototypePalletRespawner>();
            respawner.Schedule(gameObject.name, originalPosition, originalScale, originalRotation, wheelType);
            Debug.Log("Zavod: pallet is empty. A new pallet of type " + wheelType + " will appear in 10 seconds.");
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

    private void EnsureTypeLabel()
    {
        PalletWheelTypeLabel label = GetComponent<PalletWheelTypeLabel>();
        if (label == null)
            label = gameObject.AddComponent<PalletWheelTypeLabel>();

        // Pallet 1 is on the -Z side and faces +Z into the workspace.
        // Pallet 2 is on the +Z side and faces -Z into the workspace.
        bool positiveZFace = gameObject.name.EndsWith("1");
        label.SetText(wheelType, positiveZFace);
    }
}

/// <summary>
/// Keeps the wheel type readable on the inward-facing side of each pallet.
/// </summary>
public sealed class PalletWheelTypeLabel : MonoBehaviour
{
    private TextMesh textMesh;

    public void SetText(string value, bool positiveZFace)
    {
        if (textMesh == null)
        {
            TextMesh existing = GetComponentInChildren<TextMesh>();
            if (existing != null && existing.gameObject.name == "Pallet Wheel Type Label")
                textMesh = existing;
            else
            {
                GameObject label = new GameObject("Pallet Wheel Type Label");
                label.transform.SetParent(transform, false);
                textMesh = label.AddComponent<TextMesh>();
                textMesh.anchor = TextAnchor.MiddleCenter;
                textMesh.alignment = TextAlignment.Center;
                textMesh.fontSize = 64;
                textMesh.characterSize = 0.1f;
                textMesh.color = Color.white;
            }
        }

        textMesh.text = value;

        // Keep long wheel type names inside the pallet marking area.
        float textScale = !string.IsNullOrEmpty(value) && value.Length > 8 ? 0.5f : 1f;

        // Exact Transform values from the Unity scene:
        // Left pallet (Pallet 1) and right pallet (Pallet 2).
        bool isPallet1 = gameObject.name.EndsWith("1");
        textMesh.transform.localPosition = new Vector3(-0.52f, 0.04f, 0f);
        textMesh.transform.localRotation = Quaternion.Euler(
            0f, isPallet1 ? -270f : 90f, 0f);
        textMesh.transform.localScale = new Vector3(0.3f, 0.15f, 0.18f) * textScale;

        WheelTypeUtility.ConfigureDepthTest(textMesh, Color.white);
    }
}

/// <summary>
/// Keeps the respawn timer alive after the empty pallet is destroyed.
/// </summary>
public sealed class PrototypePalletRespawner : MonoBehaviour
{
    public void Schedule(string palletName, Vector3 position, Vector3 scale, Quaternion rotation, string wheelType)
    {
        StartCoroutine(RespawnAfterDelay(palletName, position, scale, rotation, wheelType));
    }

    private IEnumerator RespawnAfterDelay(string palletName, Vector3 position, Vector3 scale, Quaternion rotation, string wheelType)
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
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", Color.black);
            if (material.HasProperty("_Color")) material.SetColor("_Color", Color.black);
        }

        pallet.AddComponent<PrototypeBoxTargeting>();
        PrototypePalletInventory inventory = pallet.AddComponent<PrototypePalletInventory>();
        inventory.SetWheelType(wheelType);

        Debug.Log("Zavod: replacement pallet spawned with 28 wheels of type " + wheelType + ".");
        Destroy(gameObject);
    }
}