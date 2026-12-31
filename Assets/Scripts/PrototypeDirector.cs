using UnityEngine;

/// <summary>
/// Factory director periodically walks up to the player, pauses, then returns to his post.
/// </summary>
public sealed class PrototypeDirectorBehaviour : MonoBehaviour
{
    private Transform player;
    private Animator animator;
    private Vector3 homePosition;
    private Vector3 approachDirection;
    private int state; // 0 wait, 1 approach, 2 pause, 3 retreat
    private float stateTimer;

    private const float WalkSpeed = 1.65f;
    private const float StopDistance = 2.25f;
    private const float PauseNearPlayer = 2.5f;
    private const float PauseAtPost = 5f;
    private const float TurnSpeed = 6f;

    private void Start()
    {
        homePosition = transform.position;
        animator = GetComponent<Animator>();
        if (animator != null)
        {
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            animator.SetBool("Walking", false);
            animator.SetBool("Running", false);
        }

        PrototypePlayer playerController = FindFirstObjectByType<PrototypePlayer>();
        if (playerController != null)
        {
            player = playerController.transform;
            Vector3 away = transform.position - player.position;
            away.y = 0f;
            approachDirection = away.sqrMagnitude > 0.001f ? away.normalized : -transform.forward;
        }

        state = 0;
        stateTimer = 1.5f;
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

        stateTimer -= Time.deltaTime;
        switch (state)
        {
            case 0:
                SetWalking(false);
                if (stateTimer <= 0f)
                    state = 1;
                break;

            case 1:
            {
                Vector3 target = player.position + approachDirection * StopDistance;
                target.y = homePosition.y;
                MoveTowards(target);
                FaceTowards(player.position);
                if (HorizontalDistance(transform.position, target) <= 0.12f)
                {
                    state = 2;
                    stateTimer = PauseNearPlayer;
                    FaceTowards(player.position);
                    SetWalking(false);
                }
                break;
            }

            case 2:
                SetWalking(false);
                FaceTowards(player.position);
                if (stateTimer <= 0f)
                    state = 3;
                break;

            case 3:
                MoveTowards(homePosition);
                FaceTowards(homePosition + approachDirection);
                if (HorizontalDistance(transform.position, homePosition) <= 0.12f)
                {
                    transform.position = homePosition;
                    SetWalking(false);
                    state = 0;
                    stateTimer = PauseAtPost;
                }
                break;
        }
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
        if (animator == null)
            return;

        animator.SetBool("Walking", walking);
        animator.SetBool("Running", false);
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

        PrototypeDirectorBehaviour behaviour = director.GetComponent<PrototypeDirectorBehaviour>();
        if (behaviour == null)
            director.AddComponent<PrototypeDirectorBehaviour>();
    }
}
