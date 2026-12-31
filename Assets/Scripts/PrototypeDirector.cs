using UnityEngine;

/// <summary>
/// Places the factory director (Character 01) beside the production area.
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

        Bounds bounds = floor.GetComponent<Renderer>().bounds;
        Vector3 position = new Vector3(
            bounds.max.x - 1.5f,
            bounds.max.y,
            bounds.center.z + 1.5f);

        GameObject director = Object.Instantiate(prefab, position, Quaternion.identity);
        director.name = "Factory Director";
        director.transform.localScale = Vector3.one;
        director.transform.LookAt(new Vector3(bounds.center.x, position.y, bounds.center.z));

        Animator animator = director.GetComponent<Animator>();
        if (animator != null)
        {
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        }

        AddBlackGlasses(director.transform);
    }

    private static Transform FindDeep(Transform root, string targetName)
    {
        if (root.name == targetName)
            return root;

        for (int i = 0; i < root.childCount; i++)
        {
            Transform found = FindDeep(root.GetChild(i), targetName);
            if (found != null)
                return found;
        }

        return null;
    }

    private static void AddBlackGlasses(Transform character)
    {
        Transform head = FindDeep(character, "mixamorig:Head");
        if (head == null)
        {
            Debug.LogWarning("Zavod: Director head bone was not found; glasses were not added.");
            return;
        }

        CreateLens(head, "Director Left Lens", new Vector3(-0.055f, 0.105f, 0.105f));
        CreateLens(head, "Director Right Lens", new Vector3(0.055f, 0.105f, 0.105f));

        GameObject bridge = GameObject.CreatePrimitive(PrimitiveType.Cube);
        bridge.name = "Director Glasses Bridge";
        bridge.transform.SetParent(head, false);
        bridge.transform.localPosition = new Vector3(0f, 0.105f, 0.11f);
        bridge.transform.localRotation = Quaternion.identity;
        bridge.transform.localScale = new Vector3(0.035f, 0.018f, 0.018f);
        SetBlack(bridge);
    }

    private static void CreateLens(Transform head, string lensName, Vector3 localPosition)
    {
        GameObject lens = GameObject.CreatePrimitive(PrimitiveType.Cube);
        lens.name = lensName;
        lens.transform.SetParent(head, false);
        lens.transform.localPosition = localPosition;
        lens.transform.localRotation = Quaternion.identity;
        lens.transform.localScale = new Vector3(0.075f, 0.045f, 0.018f);
        SetBlack(lens);
    }

    private static void SetBlack(GameObject target)
    {
        Collider collider = target.GetComponent<Collider>();
        if (collider != null)
            Object.Destroy(collider);

        Renderer renderer = target.GetComponent<Renderer>();
        if (renderer == null)
            return;

        Material material = renderer.material;
        material.color = new Color(0.015f, 0.015f, 0.018f);
        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", material.color);
        if (material.HasProperty("_Color"))
            material.SetColor("_Color", material.color);
    }
}
