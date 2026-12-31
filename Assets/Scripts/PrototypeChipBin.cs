using UnityEngine;

public sealed class PrototypeChipBin : MonoBehaviour
{
    private const float InnerWidth = 2.34f;
    private const float InnerLength = 1.84f;
    private const int MaxChips = 3000;
    private const float PickupDistance = 5f;

    private int chipCount;
    private Vector3 homePosition;
    private Quaternion homeRotation;
    private bool isBeingMoved;
    private bool isWaitingForForklift;
    private bool isBeingServiced;
    private bool isReturned = true;

    public bool IsFull => chipCount >= MaxChips;
    public int ChipCount => chipCount;
    public int Capacity => MaxChips;
    public bool IsReturnedToMachine => isReturned && !isBeingMoved && !isWaitingForForklift && !isBeingServiced;
    public Vector3 HomePosition => homePosition;

    private void Awake()
    {
        homePosition = transform.position;
        homeRotation = transform.rotation;
    }

    public bool BeginManualMove()
    {
        if (!IsReturnedToMachine) return false;
        isBeingMoved = true;
        isReturned = false;
        return true;
    }

    public void MoveManually(Vector3 worldPosition)
    {
        if (!isBeingMoved) return;
        Vector3 delta = worldPosition - transform.position;
        delta.y = 0f;
        transform.position += Vector3.ClampMagnitude(delta, 8f * Time.deltaTime);
    }

    public bool EndManualMove()
    {
        if (!isBeingMoved) return false;
        isBeingMoved = false;

        Vector3 current = transform.position;
        Vector3 home = homePosition;
        current.y = 0f;
        home.y = 0f;
        if (Vector3.Distance(current, home) < PickupDistance)
        {
            transform.position = homePosition;
            transform.rotation = homeRotation;
            isReturned = true;
            return false;
        }

        isWaitingForForklift = true;
        PrototypeForkliftService.GetOrCreate().RequestPickup(this);
        return true;
    }

    public void SetServicing(bool value)
    {
        isBeingServiced = value;
        if (value) isWaitingForForklift = false;
    }

    public void ClearAtServiceArea()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);
            if (child.name == "Metal Chip")
                Object.Destroy(child.gameObject);
        }
        chipCount = 0;
    }

    public void CompleteReturn()
    {
        transform.SetParent(null, true);
        transform.position = homePosition;
        transform.rotation = homeRotation;
        isBeingMoved = false;
        isWaitingForForklift = false;
        isBeingServiced = false;
        isReturned = true;
    }

    public void AddChips(int amount)
    {
        if (!IsReturnedToMachine) return;
        for (int i = 0; i < amount && chipCount < MaxChips; i++)
        {
            GameObject chip = GameObject.CreatePrimitive(PrimitiveType.Cube);
            chip.name = "Metal Chip";
            chip.transform.SetParent(transform, false);

            float size = Random.Range(0.035f, 0.09f);
            float fillHeight = Mathf.Min(1.95f, 0.12f + chipCount * 0.0045f);
            chip.transform.localPosition = new Vector3(
                Random.Range(-InnerWidth * 0.46f, InnerWidth * 0.46f),
                Random.Range(0.12f, fillHeight),
                Random.Range(-InnerLength * 0.46f, InnerLength * 0.46f));
            chip.transform.localRotation = Random.rotation;
            chip.transform.localScale = new Vector3(size * Random.Range(0.7f, 1.4f),
                size * 0.45f, size * Random.Range(0.7f, 1.4f));

            Collider chipCollider = chip.GetComponent<Collider>();
            if (chipCollider != null) Object.Destroy(chipCollider);

            Renderer renderer = chip.GetComponent<Renderer>();
            if (renderer != null)
            {
                Color metal = new Color(0.48f, 0.52f, 0.56f);
                renderer.material.color = metal;
                if (renderer.material.HasProperty("_BaseColor"))
                    renderer.material.SetColor("_BaseColor", metal);
            }
            chipCount++;
        }
    }
}
