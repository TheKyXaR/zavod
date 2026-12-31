using UnityEngine;

public sealed class PrototypeChipBin : MonoBehaviour
{
    private const float InnerWidth = 2.34f;
    private const float InnerLength = 1.84f;
    private const int MaxChips = 3000;
    private int chipCount;

    public bool IsFull => chipCount >= MaxChips;
    public int ChipCount => chipCount;
    public int Capacity => MaxChips;

    public void Clear()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);
            if (child.name == "Metal Chip")
                Object.Destroy(child.gameObject);
        }
        chipCount = 0;
    }

    public void AddChips(int amount)
    {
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