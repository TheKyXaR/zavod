using UnityEngine;

/// <summary>
/// Director performs periodic unplanned inspections and reprimands the player
/// for long production stoppages, excessive swarf, or accumulated defective wheels.
/// </summary>
public sealed class PrototypeDirectorBehaviour : MonoBehaviour
{
    private enum DirectorState { Waiting, Approaching, Inspecting, Returning }

    private Transform player;
    private Animator animator;
    private Camera mainCamera;
    private Vector3 homePosition;
    private Vector3 observationPosition;
    private DirectorState state;
    private float stateTimer;
    private float inactivityReference;
    private float inactivityLimit;
    private float nextInspectionAt;
    private bool shouting;
    private string shoutText = "";

    private const float WalkSpeed = 1.65f;
    private const float WorkplaceDistance = 10f;
    private const float ShoutDurationMin = 5f;
    private const float ShoutDurationMax = 10f;
    private const float TurnSpeed = 6f;
    private const int HighChipThreshold = 2000;
    private const int HighDefectThreshold = 3;

    private void Start()
    {
        Vector3 originalPost = transform.position;
        animator = GetComponent<Animator>();
        mainCamera = Camera.main;
        if (animator != null)
        {
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            SetAnimatorBool("Walking", false);
            SetAnimatorBool("Running", false);
        }

        PrototypePlayer playerController = FindFirstObjectByType<PrototypePlayer>();
        if (playerController != null)
        {
            player = playerController.transform;
            Vector3 workplace = player.position;
            workplace.y = originalPost.y;
            homePosition = Vector3.Lerp(originalPost, workplace, 0.5f);

            Vector3 fromWorkplace = homePosition - workplace;
            fromWorkplace.y = 0f;
            Vector3 direction = fromWorkplace.sqrMagnitude > 0.001f
                ? fromWorkplace.normalized
                : -transform.forward;

            observationPosition = workplace + direction * WorkplaceDistance;
            observationPosition.y = homePosition.y;
        }
        else
        {
            homePosition = originalPost;
            observationPosition = originalPost;
        }

        transform.position = homePosition;
        inactivityReference = Time.time;
        ScheduleInactivityWarning();
        ScheduleInspection();
        state = DirectorState.Waiting;
    }

    private void Update()
    {
        if (player == null)
        {
            PrototypePlayer found = FindFirstObjectByType<PrototypePlayer>();
            if (found != null) player = found.transform;
            else return;
        }

        if (state == DirectorState.Waiting)
        {
            SetWalking(false);

            if (PrototypeProductionStats.LastProducedAt > inactivityReference)
            {
                inactivityReference = PrototypeProductionStats.LastProducedAt;
                ScheduleInactivityWarning();
            }

            bool productionStopped = Time.time - inactivityReference >= inactivityLimit;
            bool inspectionDue = Time.time >= nextInspectionAt;
            if (productionStopped || inspectionDue)
            {
                state = DirectorState.Approaching;
            }
            return;
        }

        if (state == DirectorState.Approaching)
        {
            MoveTowards(observationPosition);
            FaceTowards(player.position);
            if (HorizontalDistance(transform.position, observationPosition) <= 0.12f)
            {
                state = DirectorState.Inspecting;
                BeginInspection();
            }
            return;
        }

        if (state == DirectorState.Inspecting)
        {
            SetWalking(false);
            FaceTowards(player.position);
            stateTimer -= Time.deltaTime;
            if (stateTimer <= 0f)
            {
                shouting = false;
                state = DirectorState.Returning;
            }
            return;
        }

        if (state == DirectorState.Returning)
        {
            MoveTowards(homePosition);
            FaceTowards(homePosition + (homePosition - observationPosition));
            if (HorizontalDistance(transform.position, homePosition) <= 0.12f)
            {
                transform.position = homePosition;
                SetWalking(false);
                state = DirectorState.Waiting;
                inactivityReference = Mathf.Max(Time.time, PrototypeProductionStats.LastProducedAt);
                ScheduleInactivityWarning();
                ScheduleInspection();
            }
        }
    }

    private void BeginInspection()
    {
        string reason = GetInspectionComplaint();
        if (string.IsNullOrEmpty(reason))
        {
            shoutText = "Перевірка завершена. Продовжуйте роботу.";
            shouting = false;
            stateTimer = 2f;
            return;
        }

        shoutText = reason;
        shouting = true;
        PrototypeProductionStats.RegisterDirectorShout();
        stateTimer = Random.Range(ShoutDurationMin, ShoutDurationMax);
        SetAnimatorTriggerIfPresent("Shout");
    }

    private string GetInspectionComplaint()
    {
        if (GetTotalChipCount() >= HighChipThreshold)
            return "ЧОМУ СТІЛЬКИ СТРУЖКИ?! ПОЧИСТЬ КОНТЕЙНЕРИ!";
        if (PrototypeProductionStats.DefectiveWheels >= HighDefectThreshold)
            return "СКІЛЬКИ БРАКУ?! КОНТРОЛЮЙ ЯКІСТЬ!";
        if (Time.time - inactivityReference >= inactivityLimit)
            return "ЧОМУ НЕМАЄ ВИРОБНИЦТВА?! ПРАЦЮЙ!";
        return "";
    }

    private static int GetTotalChipCount()
    {
        int total = 0;
        PrototypeChipBin[] bins = Object.FindObjectsByType<PrototypeChipBin>(FindObjectsSortMode.None);
        foreach (PrototypeChipBin bin in bins)
            if (bin != null) total += bin.ChipCount;
        return total;
    }

    private void ScheduleInactivityWarning()
    {
        inactivityLimit = Random.Range(180f, 300f);
    }

    private void ScheduleInspection()
    {
        nextInspectionAt = Time.time + Random.Range(120f, 240f);
    }

    private void MoveTowards(Vector3 target)
    {
        Vector3 next = Vector3.MoveTowards(transform.position, target, WalkSpeed * Time.deltaTime);
        next.y = homePosition.y;
        transform.position = next;
        SetWalking(HorizontalDistance(transform.position, target) > 0.12f);
    }

    private void FaceTowards(Vector3 target)
    {
        Vector3 direction = target - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.001f) return;
        Quaternion rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, rotation, TurnSpeed * Time.deltaTime);
    }

    private void SetWalking(bool walking)
    {
        SetAnimatorBool("Walking", walking);
        SetAnimatorBool("Running", false);
    }

    private void SetAnimatorBool(string parameter, bool value)
    {
        if (animator == null) return;
        foreach (AnimatorControllerParameter item in animator.parameters)
        {
            if (item.name == parameter && item.type == AnimatorControllerParameterType.Bool)
            {
                animator.SetBool(parameter, value);
                return;
            }
        }
    }

    private void SetAnimatorTriggerIfPresent(string parameter)
    {
        if (animator == null) return;
        foreach (AnimatorControllerParameter item in animator.parameters)
        {
            if (item.name == parameter && item.type == AnimatorControllerParameterType.Trigger)
            {
                animator.SetTrigger(parameter);
                return;
            }
        }
    }

    private void OnGUI()
    {
        if (!shouting || mainCamera == null) return;
        Vector3 screen = mainCamera.WorldToScreenPoint(transform.position + Vector3.up * 2.4f);
        if (screen.z <= 0f) return;

        Rect bubble = new Rect(screen.x - 210f, Screen.height - screen.y - 30f, 420f, 60f);
        GUIStyle style = new GUIStyle(GUI.skin.box)
        {
            fontSize = 17,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter,
            wordWrap = true
        };
        GUI.Box(bubble, shoutText, style);
    }

    private static float HorizontalDistance(Vector3 a, Vector3 b)
    {
        a.y = 0f;
        b.y = 0f;
        return Vector3.Distance(a, b);
    }
}

/// <summary>
/// Spawns the Character 08 factory director beside the production area.
/// </summary>
public static class PrototypeDirector
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void CreateDirector()
    {
        if (GameObject.Find("Factory Director") != null) return;

        GameObject prefab = Resources.Load<GameObject>("Characters/DirectorCharacter");
        if (prefab == null)
        {
            Debug.LogError("Zavod: DirectorCharacter prefab was not found in Resources/Characters.");
            return;
        }

        GameObject floor = GameObject.Find("Plane");
        if (floor == null) return;
        Renderer floorRenderer = floor.GetComponent<Renderer>();
        if (floorRenderer == null) return;

        Bounds bounds = floorRenderer.bounds;
        Vector3 position = new Vector3(bounds.max.x - 1.5f, bounds.max.y, bounds.center.z + 1.5f);
        GameObject director = Object.Instantiate(prefab, position, Quaternion.identity);
        director.name = "Factory Director";
        director.transform.localScale = Vector3.one * 1.5f;
        if (director.GetComponent<PrototypeDirectorBehaviour>() == null)
            director.AddComponent<PrototypeDirectorBehaviour>();
    }
}
