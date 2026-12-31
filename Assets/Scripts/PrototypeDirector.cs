using UnityEngine;

/// <summary>
/// The director watches production. If no finished wheel leaves the line for
/// a random 3-5 minutes, he approaches the workplace, shouts, and returns.
/// </summary>
public sealed class PrototypeDirectorBehaviour : MonoBehaviour
{
    private Transform player;
    private Animator animator;
    private Camera mainCamera;
    private Vector3 homePosition;
    private Vector3 workplacePosition;
    private Vector3 observationPosition;
    private int state; // 0 wait, 1 approach, 2 shout, 3 retreat
    private float stateTimer;
    private float nextInactivityThreshold;
    private float idleReferenceTime;
    private bool shouting;

    private const float WalkSpeed = 1.65f;
    private const float WorkplaceDistance = 10f;
    private const float ShoutDurationMin = 5f;
    private const float ShoutDurationMax = 10f;
    private const float TurnSpeed = 6f;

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
            workplacePosition = player.position;
            workplacePosition.y = originalPost.y;

            // Permanent post is halfway closer to the player's workplace.
            homePosition = Vector3.Lerp(originalPost, workplacePosition, 0.5f);
            transform.position = homePosition;

            Vector3 fromWorkplace = homePosition - workplacePosition;
            fromWorkplace.y = 0f;
            Vector3 direction = fromWorkplace.sqrMagnitude > 0.001f
                ? fromWorkplace.normalized
                : -transform.forward;

            observationPosition = workplacePosition + direction * WorkplaceDistance;
            observationPosition.y = homePosition.y;
        }
        else
        {
            homePosition = originalPost;
            workplacePosition = homePosition;
            observationPosition = homePosition;
        }

        idleReferenceTime = Time.time;
        ScheduleNextComplaint();
        state = 0;
    }

    private void Update()
    {
        if (player == null)
        {
            PrototypePlayer found = FindFirstObjectByType<PrototypePlayer>();
            if (found != null)
                player = found.transform;
            else
                return;
        }

        switch (state)
        {
            case 0:
                SetWalking(false);
                // Any successful wheel resets the inactivity clock.
                if (PrototypeProductionStats.LastProducedAt > idleReferenceTime)
                    idleReferenceTime = PrototypeProductionStats.LastProducedAt;

                if (Time.time - idleReferenceTime >= nextInactivityThreshold)
                {
                    state = 1;
                }
                break;

            case 1:
                MoveTowards(observationPosition);
                FaceTowards(player.position);
                if (HorizontalDistance(transform.position, observationPosition) <= 0.12f)
                {
                    state = 2;
                    stateTimer = Random.Range(ShoutDurationMin, ShoutDurationMax);
                    shouting = true;
                    SetWalking(false);
                    SetAnimatorTriggerIfPresent("Shout");
                }
                break;

            case 2:
                SetWalking(false);
                FaceTowards(player.position);
                stateTimer -= Time.deltaTime;
                if (stateTimer <= 0f)
                {
                    shouting = false;
                    state = 3;
                }
                break;

            case 3:
                MoveTowards(homePosition);
                FaceTowards(homePosition + (homePosition - workplacePosition));
                if (HorizontalDistance(transform.position, homePosition) <= 0.12f)
                {
                    transform.position = homePosition;
                    SetWalking(false);
                    state = 0;
                    idleReferenceTime = Mathf.Max(Time.time, PrototypeProductionStats.LastProducedAt);
                    ScheduleNextComplaint();
                }
                break;
        }
    }

    private void ScheduleNextComplaint()
    {
        nextInactivityThreshold = Random.Range(180f, 300f);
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
        if (direction.sqrMagnitude < 0.001f)
            return;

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

        Rect bubble = new Rect(screen.x - 175f, Screen.height - screen.y - 28f, 350f, 56f);
        GUIStyle style = new GUIStyle(GUI.skin.box);
        style.fontSize = 17;
        style.fontStyle = FontStyle.Bold;
        style.alignment = TextAnchor.MiddleCenter;
        style.wordWrap = true;
        GUI.Box(bubble, "ГЕЙ! ЧОМУ НЕМАЄ ВИРОБНИЦТВА?!", style);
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
        if (GameObject.Find("Factory Director") != null)
            return;

        GameObject prefab = Resources.Load<GameObject>("Characters/DirectorCharacter");
        if (prefab == null)
        {
            Debug.LogError("Zavod: DirectorCharacter prefab was not found in Resources/Characters.");
            return;
        }

        GameObject floor = GameObject.Find("Plane");
        if (floor == null)
            return;

        Renderer floorRenderer = floor.GetComponent<Renderer>();
        if (floorRenderer == null)
            return;

        Bounds bounds = floorRenderer.bounds;
        Vector3 position = new Vector3(
            bounds.max.x - 1.5f,
            bounds.max.y,
            bounds.center.z + 1.5f);

        GameObject director = Object.Instantiate(prefab, position, Quaternion.identity);
        director.name = "Factory Director";
        director.transform.localScale = Vector3.one * 1.5f;

        if (director.GetComponent<PrototypeDirectorBehaviour>() == null)
            director.AddComponent<PrototypeDirectorBehaviour>();
    }
}
