using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public sealed class PrototypeForkliftService : MonoBehaviour
{
    private enum JobState { Waiting, DrivingToBin, Lifting, DrivingToService, Cleaning, Returning, Lowering }

    private static PrototypeForkliftService instance;
    private readonly Queue<PrototypeChipBin> queue = new Queue<PrototypeChipBin>();

    private const float DispatchDelay = 30f;
    private const float DriveSpeed = 3.2f;
    private const float TurnSpeed = 4f;
    private const float ServiceDistance = 18f;
    private const float ArrivalDistance = 0.8f;

    private GameObject forklift;
    private Transform forkPlatform;
    private PrototypeChipBin activeBin;
    private JobState state;
    private float timer;
    private Vector3 servicePosition;
    private Vector3 serviceDirection;
    private Vector3 forkBaseLocalPosition;
    private bool hasForkBasePosition;

    public static PrototypeForkliftService GetOrCreate()
    {
        if (instance != null) return instance;
        GameObject host = new GameObject("Automatic Forklift Service");
        instance = host.AddComponent<PrototypeForkliftService>();
        return instance;
    }

    public void RequestPickup(PrototypeChipBin bin)
    {
        if (bin == null) return;
        if (activeBin == bin) return;
        foreach (PrototypeChipBin queued in queue)
            if (queued == bin) return;
        queue.Enqueue(bin);
        Debug.Log("Zavod: forklift pickup queued for " + bin.name + ".");
    }

    private void Update()
    {
        if (activeBin == null)
        {
            while (queue.Count > 0 && activeBin == null)
                activeBin = queue.Dequeue();
            if (activeBin == null) return;

            EnsureForklift(activeBin);
            if (forklift == null) return;
            timer = DispatchDelay;
            state = JobState.Waiting;
            Debug.Log("Zavod: forklift will arrive in 30 seconds for " + activeBin.name + ".");
        }

        switch (state)
        {
            case JobState.Waiting:
                timer -= Time.deltaTime;
                if (timer <= 0f) state = JobState.DrivingToBin;
                break;

            case JobState.DrivingToBin:
                Vector3 pickupDirection = activeBin.transform.position - activeBin.HomePosition;
                pickupDirection.y = 0f;
                if (pickupDirection.sqrMagnitude < 0.01f) pickupDirection = forklift.transform.forward;
                pickupDirection.Normalize();
                Vector3 pickupPoint = activeBin.transform.position - pickupDirection * 1.7f;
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
                Vector3 returnPoint = activeBin.HomePosition + serviceDirection * 1.7f;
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
        }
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

        Vector3 away = bin.transform.position - bin.HomePosition;
        away.y = 0f;
        if (away.sqrMagnitude < 0.01f) away = Vector3.right;
        away.Normalize();

        Vector3 spawn = bin.transform.position - away * 12f;
        spawn.y = bin.HomePosition.y - 0.9f;
        forklift = Instantiate(prefab, spawn, Quaternion.LookRotation(away, Vector3.up));
        forklift.name = "Automatic Forklift";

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
        state = JobState.Waiting;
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
