using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public sealed class PrototypeForkliftService : MonoBehaviour
{
    private enum JobState { Parked, Waiting, DrivingToBin, Lifting, DrivingToService, Cleaning, Returning, Lowering, DrivingToParking }

    private static PrototypeForkliftService instance;
    private readonly Queue<PrototypeChipBin> queue = new Queue<PrototypeChipBin>();

    private const float DispatchDelay = 10f;
    private const float DriveSpeed = 22.4f;
    private const float TurnSpeed = 4f;
    private const float ServiceDistance = 18f;
    private const float ArrivalDistance = 0.8f;
    private const float ForkApproachDistance = 3.1f;

    private GameObject forklift;
    private Transform forkPlatform;
    private PrototypeChipBin activeBin;
    private JobState state = JobState.Parked;
    private float timer;
    private Vector3 servicePosition;
    private Vector3 serviceDirection;
    private Vector3 parkingPosition;
    private Quaternion parkingRotation;
    private Vector3 forkBaseLocalPosition;
    private bool hasForkBasePosition;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void SpawnParkedForkliftAtSceneStart()
    {
        GetOrCreate();
    }

    public static PrototypeForkliftService GetOrCreate()
    {
        if (instance != null) return instance;
        GameObject host = new GameObject("Automatic Forklift Service");
        instance = host.AddComponent<PrototypeForkliftService>();
        return instance;
    }

    private void Start()
    {
        ConfigureParkingBay();
        EnsureForklift(null);
        if (forklift != null)
        {
            forklift.transform.SetPositionAndRotation(parkingPosition, parkingRotation);
            state = JobState.Parked;
        }
    }

    public void RequestPickup(PrototypeChipBin bin)
    {
        if (bin == null) return;
        if (activeBin == bin) return;
        foreach (PrototypeChipBin queued in queue)
            if (queued == bin) return;
        queue.Enqueue(bin);
    }

    private void Update()
    {
        // Keep processing the parking-return state even after the serviced bin is released.
        if (activeBin == null && state != JobState.DrivingToParking)
        {
            while (queue.Count > 0 && activeBin == null)
                activeBin = queue.Dequeue();

            if (activeBin == null) return;
            if (forklift == null) EnsureForklift(activeBin);
            if (forklift == null) return;

            timer = DispatchDelay;
            state = JobState.Waiting;
            Debug.Log("Zavod: forklift will leave its parking bay in 10 seconds for " + activeBin.name + ".");
        }

        switch (state)
        {
            case JobState.Parked:
                break;

            case JobState.Waiting:
                timer -= Time.deltaTime;
                if (timer <= 0f) state = JobState.DrivingToBin;
                break;

            case JobState.DrivingToBin:
                Vector3 pickupDirection = activeBin.transform.position - activeBin.HomePosition;
                pickupDirection.y = 0f;
                if (pickupDirection.sqrMagnitude < 0.01f) pickupDirection = forklift.transform.forward;
                pickupDirection.Normalize();
                Vector3 pickupPoint = activeBin.transform.position - pickupDirection * ForkApproachDistance;
                pickupPoint.y = forklift.transform.position.y;
                DriveTowards(pickupPoint);
                if (HorizontalDistance(forklift.transform.position, pickupPoint) <= ArrivalDistance)
                {
                    if (forkPlatform != null && hasForkBasePosition)
                        StartCoroutine(LiftAndAttach());
                    else
                        AttachBin();
                }
                break;

            case JobState.DrivingToService:
                DriveTowards(servicePosition);
                if (HorizontalDistance(forklift.transform.position, servicePosition) <= ArrivalDistance)
                {
                    state = JobState.Cleaning;
                    timer = 2.5f;
                }
                break;

            case JobState.Cleaning:
                timer -= Time.deltaTime;
                if (timer <= 0f)
                {
                    activeBin.ClearAtServiceArea();
                    state = JobState.Returning;
                }
                break;

            case JobState.Returning:
                Vector3 returnPoint = activeBin.HomePosition + serviceDirection * ForkApproachDistance;
                returnPoint.y = forklift.transform.position.y;
                DriveTowards(returnPoint);
                if (HorizontalDistance(forklift.transform.position, returnPoint) <= ArrivalDistance)
                {
                    if (forkPlatform != null && hasForkBasePosition)
                        StartCoroutine(LowerAndRelease());
                    else
                        ReleaseBin();
                }
                break;

            case JobState.DrivingToParking:
                DriveTowards(parkingPosition);
                if (HorizontalDistance(forklift.transform.position, parkingPosition) <= ArrivalDistance)
                {
                    forklift.transform.SetPositionAndRotation(parkingPosition, parkingRotation);
                    state = JobState.Parked;
                    Debug.Log("Zavod: forklift returned to its parking bay.");
                }
                break;
        }
    }

    private void ConfigureParkingBay()
    {
        GameObject floor = GameObject.Find("Plane");
        Renderer floorRenderer = floor != null ? floor.GetComponent<Renderer>() : null;
        if (floorRenderer == null)
        {
            parkingPosition = new Vector3(30f, 0.9f, 30f);
            parkingRotation = Quaternion.Euler(0f, 225f, 0f);
            return;
        }

        Bounds bounds = floorRenderer.bounds;
        parkingPosition = new Vector3(bounds.max.x - 9f, bounds.max.y + 0.05f, bounds.max.z - 9f);
        parkingRotation = Quaternion.Euler(0f, 225f, 0f);

        if (GameObject.Find("Forklift Parking Bay") != null) return;

        GameObject bay = GameObject.CreatePrimitive(PrimitiveType.Cube);
        bay.name = "Forklift Parking Bay";
        bay.transform.position = new Vector3(parkingPosition.x, bounds.max.y + 0.015f, parkingPosition.z);
        bay.transform.rotation = parkingRotation;
        bay.transform.localScale = new Vector3(4.5f, 0.03f, 2.8f);
        SetColor(bay, new Color(0.16f, 0.18f, 0.2f));

        CreateParkingLine(bay.transform, "Parking Line Left", -1.9f);
        CreateParkingLine(bay.transform, "Parking Line Right", 1.9f);
        CreateParkingLabel(bay.transform);
    }

    private static void CreateParkingLine(Transform parent, string objectName, float localX)
    {
        GameObject line = GameObject.CreatePrimitive(PrimitiveType.Cube);
        line.name = objectName;
        line.transform.SetParent(parent, false);
        line.transform.localPosition = new Vector3(localX, 0.52f, 0f);
        line.transform.localScale = new Vector3(0.08f, 0.04f, 2.5f);
        SetColor(line, new Color(1f, 0.78f, 0.12f));
        Collider col = line.GetComponent<Collider>();
        if (col != null) Destroy(col);
    }

    private static void CreateParkingLabel(Transform parent)
    {
        GameObject sign = new GameObject("Parking Bay Label");
        sign.transform.SetParent(parent, false);
        sign.transform.localPosition = new Vector3(0f, 0.55f, -0.85f);
        TextMesh text = sign.AddComponent<TextMesh>();
        text.text = "FORKLIFT PARKING";
        text.anchor = TextAnchor.MiddleCenter;
        text.alignment = TextAlignment.Center;
        text.characterSize = 0.12f;
        text.fontSize = 48;
        text.color = Color.white;
        sign.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
    }

    private static void SetColor(GameObject target, Color color)
    {
        Renderer renderer = target.GetComponent<Renderer>();
        if (renderer == null) return;
        renderer.material.color = color;
        if (renderer.material.HasProperty("_BaseColor"))
            renderer.material.SetColor("_BaseColor", color);
    }

    private void EnsureForklift(PrototypeChipBin bin)
    {
        if (forklift != null) return;
        GameObject prefab = Resources.Load<GameObject>("Forklift");
        if (prefab == null)
        {
            Debug.LogError("Zavod: Assets/Resources/Forklift.prefab is missing. Forklift service cannot start.");
            return;
        }

        if (bin != null && parkingPosition == Vector3.zero)
            ConfigureParkingBay();

        forklift = Instantiate(prefab, parkingPosition, parkingRotation);
        forklift.name = "Automatic Forklift";
        forklift.transform.localScale = Vector3.one * 3f;

        Rigidbody body = forklift.GetComponent<Rigidbody>();
        if (body != null)
        {
            body.isKinematic = true;
            body.useGravity = false;
        }

        MonoBehaviour[] behaviours = forklift.GetComponents<MonoBehaviour>();
        foreach (MonoBehaviour behaviour in behaviours)
            behaviour.enabled = false;

        forkPlatform = FindDeep(forklift.transform, "fork platform");
        if (forkPlatform == null)
            forkPlatform = FindDeep(forklift.transform, "fork platform (1)");
        if (forkPlatform != null)
        {
            forkBaseLocalPosition = forkPlatform.localPosition;
            hasForkBasePosition = true;
        }
    }

    private IEnumerator LiftAndAttach()
    {
        state = JobState.Lifting;
        float targetY = forkBaseLocalPosition.y + 0.9f;
        while (forkPlatform != null && forkPlatform.localPosition.y < targetY)
        {
            Vector3 p = forkPlatform.localPosition;
            p.y = Mathf.MoveTowards(p.y, targetY, 0.8f * Time.deltaTime);
            forkPlatform.localPosition = p;
            yield return null;
        }
        AttachBin();
    }

    private void AttachBin()
    {
        if (activeBin == null) return;
        Vector3 away = activeBin.transform.position - activeBin.HomePosition;
        away.y = 0f;
        activeBin.SetServicing(true);
        Transform parent = forkPlatform != null ? forkPlatform : forklift.transform;
        activeBin.transform.SetParent(parent, true);
        activeBin.transform.position = parent.position + forklift.transform.forward * 1.55f + Vector3.up * 1.1f;
        activeBin.transform.rotation = Quaternion.Euler(0f, forklift.transform.eulerAngles.y, 0f);

        if (away.sqrMagnitude < 0.01f) away = -forklift.transform.forward;
        serviceDirection = away.normalized;
        servicePosition = activeBin.HomePosition + serviceDirection * ServiceDistance;
        servicePosition.y = forklift.transform.position.y;
        state = JobState.DrivingToService;
    }

    private IEnumerator LowerAndRelease()
    {
        state = JobState.Lowering;
        while (forkPlatform != null && forkPlatform.localPosition.y > forkBaseLocalPosition.y)
        {
            Vector3 p = forkPlatform.localPosition;
            p.y = Mathf.MoveTowards(p.y, forkBaseLocalPosition.y, 0.8f * Time.deltaTime);
            forkPlatform.localPosition = p;
            yield return null;
        }
        ReleaseBin();
    }

    private void ReleaseBin()
    {
        if (activeBin == null) return;
        activeBin.CompleteReturn();
        Debug.Log("Zavod: forklift returned and emptied " + activeBin.name + ".");
        activeBin = null;
        state = JobState.DrivingToParking;
    }

    private void DriveTowards(Vector3 target)
    {
        Vector3 direction = target - forklift.transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.01f) return;
        Quaternion desired = Quaternion.LookRotation(direction.normalized, Vector3.up);
        forklift.transform.rotation = Quaternion.Slerp(forklift.transform.rotation, desired, TurnSpeed * Time.deltaTime);
        Vector3 next = Vector3.MoveTowards(forklift.transform.position, target, DriveSpeed * Time.deltaTime);
        next.y = forklift.transform.position.y;
        forklift.transform.position = next;
    }

    private static Transform FindDeep(Transform root, string targetName)
    {
        if (root.name == targetName) return root;
        for (int i = 0; i < root.childCount; i++)
        {
            Transform found = FindDeep(root.GetChild(i), targetName);
            if (found != null) return found;
        }
        return null;
    }

    private static float HorizontalDistance(Vector3 a, Vector3 b)
    {
        a.y = 0f;
        b.y = 0f;
        return Vector3.Distance(a, b);
    }
}
