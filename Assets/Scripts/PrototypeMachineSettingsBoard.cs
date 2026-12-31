using UnityEngine;

/// <summary>
/// Grey machine-mounted plate that opens the CNC wheel-type configuration window.
/// </summary>
public sealed class PrototypeMachineSettingsBoard : MonoBehaviour
{
    private static PrototypeMachineSettingsBoard activeBoard;
    private static bool windowOpen;
    private static GUIStyle titleStyle;
    private static GUIStyle buttonStyle;
    private static GUIStyle bodyStyle;
    private PrototypeMachine machine;

    public static bool IsWindowOpen => windowOpen;

    private void Awake()
    {
        machine = GetComponentInParent<PrototypeMachine>();
    }

    public void Open()
    {
        if (windowOpen || machine == null || !machine.CanAcceptWheel)
            return;

        activeBoard = this;
        windowOpen = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Update()
    {
        if (windowOpen && activeBoard == this && Input.GetKeyDown(KeyCode.Escape))
            Close();
    }

    private void OnGUI()
    {
        if (!windowOpen || activeBoard != this || machine == null)
            return;

        EnsureStyles();
        float width = Mathf.Min(520f, Screen.width - 32f);
        float height = 330f;
        Rect panel = new Rect((Screen.width - width) * 0.5f,
            (Screen.height - height) * 0.5f, width, height);

        GUI.Box(panel, GUIContent.none);
        GUI.Label(new Rect(panel.x + 24f, panel.y + 18f, width - 48f, 38f),
            "НАЛАШТУВАННЯ ЧПУ", titleStyle);
        GUI.Label(new Rect(panel.x + 24f, panel.y + 66f, width - 48f, 28f),
            "Дозволений тип колеса: " + machine.ConfiguredWheelType, bodyStyle);

        string[] types = WheelTypeUtility.GetAllTypes();
        float buttonWidth = (width - 64f) / 3f;
        for (int i = 0; i < types.Length; i++)
        {
            int column = i % 3;
            int row = i / 3;
            Rect buttonRect = new Rect(
                panel.x + 24f + column * (buttonWidth + 8f),
                panel.y + 112f + row * 54f,
                buttonWidth,
                42f);

            string caption = types[i] == machine.ConfiguredWheelType
                ? types[i] + "  ✓"
                : types[i];

            if (GUI.Button(buttonRect, caption, buttonStyle))
                machine.SetConfiguredWheelType(types[i]);
        }

        GUI.Label(new Rect(panel.x + 24f, panel.y + 232f, width - 48f, 30f),
            machine.IsWorking ? "Машина зараз працює." :
            machine.IsComplete ? "Спочатку заберіть колесо з машини." :
            "Колесо іншого типу автоматично стане браком.", bodyStyle);

        if (GUI.Button(new Rect(panel.x + width - 144f, panel.y + height - 52f, 120f, 32f),
            "Закрити", buttonStyle))
            Close();
    }

    private static void EnsureStyles()
    {
        if (titleStyle != null) return;

        titleStyle = new GUIStyle(GUI.skin.label);
        titleStyle.fontSize = 16;
        titleStyle.fontStyle = FontStyle.Bold;
        titleStyle.alignment = TextAnchor.MiddleCenter;

        buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = 13;
        buttonStyle.fontStyle = FontStyle.Bold;

        bodyStyle = new GUIStyle(GUI.skin.label);
        bodyStyle.fontSize = 12;
        bodyStyle.wordWrap = true;
    }

    private void Close()
    {
        windowOpen = false;
        activeBoard = null;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}