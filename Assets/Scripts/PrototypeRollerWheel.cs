using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// Processes a wheel after it is placed on the rollers.
/// Green wheels travel away from the player and disappear; yellow wheels can be picked up and reprocessed.
/// </summary>
public sealed class PrototypeRollerWheel : MonoBehaviour
{
    private enum RollerResult
    {
        Processing,
        Yellow,
        Green,
        MovingAway
    }

    private const float ProcessingDuration = 3f;
    private const float TravelSpeed = 2.5f;
    private const float EndOffset = 0.75f;

    private RollerResult result = RollerResult.Processing;
    private bool isWaitingForAirBlow = true;
    private bool isProcessing;
    private Renderer wheelBody;
    private Bounds rollersBounds;
    private Transform player;
    private int machineAttempts;
    private string wheelType = "Volvo|212";
    private string kokile = "К1";

    public static float GreenChancePercent { get; set; } = 50f;

    public bool CanBePickedUp => result == RollerResult.Yellow;
    public bool IsWaitingForAirBlow => isWaitingForAirBlow;
    public int MachineAttempts => machineAttempts;
    public string WheelType => wheelType;
    public string Kokile => kokile;

    public void BeginProcessing(Bounds bounds, Transform playerTransform, Renderer bodyRenderer, int attempts, string type, string wheelKokile = "К1")
    {
        rollersBounds = bounds;
        player = playerTransform;
        wheelBody = bodyRenderer;
        machineAttempts = Mathf.Max(0, attempts);
        wheelType = WheelTypeUtility.IsValid(type) ? type : "Volvo|212";
        kokile = WheelTypeUtility.IsValidKokile(wheelKokile) ? wheelKokile : "К1";
        isWaitingForAirBlow = true;
        isProcessing = false;
    }

    public bool BlowWithAir()
    {
        if (!isWaitingForAirBlow || isProcessing) return false;
        isWaitingForAirBlow = false;
        isProcessing = true;
        StartCoroutine(ProcessWheel());
        return true;
    }

    private IEnumerator ProcessWheel()
    {
        yield return new WaitForSeconds(ProcessingDuration);
        isProcessing = false;

        // Equal probability: 0 = yellow (needs correction), 1 = green (successful output).
        bool successful = UnityEngine.Random.value * 100f < GreenChancePercent;
        if (successful)
        {
            PrototypeProductionStats.RegisterProducedWheel();
            result = RollerResult.Green;
            SetBodyColor(Color.green);
            StartCoroutine(MoveAwayAndDisappear());
        }
        else
        {
            result = RollerResult.Yellow;
            SetBodyColor(Color.yellow);
            Debug.Log("Zavod: air-blow inspection result is yellow. The wheel needs correction and reprocessing.");
        }
    }

    private IEnumerator MoveAwayAndDisappear()
    {
        result = RollerResult.MovingAway;

        // Travel along the long X axis, in the direction away from the player.
        float direction = player != null && player.position.x > transform.position.x ? -1f : 1f;
        float targetX = rollersBounds.center.x + direction * (rollersBounds.size.x * 0.5f + EndOffset);

        while ((targetX - transform.position.x) * direction > 0f)
        {
            Vector3 position = transform.position;
            position.x = Mathf.MoveTowards(position.x, targetX, TravelSpeed * Time.deltaTime);
            transform.position = position;
            yield return null;
        }

        Debug.Log("Zavod: green wheel reached the end of the rollers and disappeared.");
        Destroy(gameObject);
    }

    public void PickUp(Transform hand, Vector3 localPosition, Quaternion localRotation)
    {
        if (!CanBePickedUp || hand == null)
            return;

        StopAllCoroutines();
        transform.SetParent(hand, false);
        transform.localPosition = localPosition;
        transform.localRotation = localRotation;

        Collider wheelCollider = GetComponent<Collider>();
        if (wheelCollider != null)
            Destroy(wheelCollider);

        Destroy(this);
        Debug.Log("Zavod: yellow wheel " + wheelType + " picked up for another machine cycle.");
    }

    private void SetBodyColor(Color color)
    {
        if (wheelBody == null)
            return;

        Material material = wheelBody.material;
        material.color = color;
        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color"))
            material.SetColor("_Color", color);
    }
}