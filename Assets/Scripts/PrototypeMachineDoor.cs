using System.Collections;
using UnityEngine;

public sealed class PrototypeMachineDoor : MonoBehaviour
{
    private Transform doorLeaf;
    private Vector3 closedPosition;
    private Vector3 openPosition;
    private Coroutine movement;
    private const float OpenCloseDuration = 0.8f;
    public bool IsOpen => doorLeaf != null && Vector3.Distance(doorLeaf.localPosition, openPosition) < 0.001f;

    public void Configure(Transform leaf, Vector3 closedLocalPosition, float openLocalX)
    {
        doorLeaf = leaf;
        closedPosition = closedLocalPosition;
        openPosition = new Vector3(openLocalX, closedLocalPosition.y, closedLocalPosition.z);
        doorLeaf.localPosition = openPosition; // Machines start with doors open.
    }

    public void Close(float duration)
    {
        if (doorLeaf == null) return;
        if (movement != null) StopCoroutine(movement);
        movement = StartCoroutine(MoveDoor(closedPosition, Mathf.Max(0.05f, duration)));
    }

    public void Open()
    {
        if (doorLeaf == null) return;
        if (movement != null) StopCoroutine(movement);
        movement = StartCoroutine(MoveDoor(openPosition, OpenCloseDuration));
    }

    public IEnumerator OpenAndWait()
    {
        if (doorLeaf == null) yield break;
        Open();
        if (movement != null)
            yield return movement;
    }

    private IEnumerator MoveDoor(Vector3 target, float duration)
    {
        Vector3 start = doorLeaf.localPosition;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            t = t * t * (3f - 2f * t);
            doorLeaf.localPosition = Vector3.Lerp(start, target, t);
            yield return null;
        }
        doorLeaf.localPosition = target;
        movement = null;
    }
}