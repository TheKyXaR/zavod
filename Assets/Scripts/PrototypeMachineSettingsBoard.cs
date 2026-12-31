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
        if (machine == null)
            machine = GetComponentInParent<PrototypeMachine>();
    }

    public void Initialize(PrototypeMachine targetMachine)
    {
        machine = targetMachine;
    }

    public void Open()
    {
        if (windowOpen || machine == null || !machine.CanConfigureSettings)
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
        float height = 390f;
        Rect panel = new Rect((Screen.width - width) * 0.5f,
            (Screen.height - height) * 0.5f, width, height);

        Color previousColor = GUI.color;
        if (machine.IsChipBinFull)
            GUI.color = new Color(1f, 0.48f, 0.48f);
        GUI.Box(panel, GUIContent.none);
        GUI.color = previousColor;

        GUI.Label(new Rect(panel.x + 24f, panel.y + 18f, width - 48f, 38f),
            "НАЛАШТУВАННЯ ЧПУ", titleStyle);
        GUI.Label(new Rect(panel.x + 24f, panel.y + 60f, width - 48f, 24f),
            "Дозволений тип колеса: " + machine.ConfiguredWheelType, bodyStyle);

        string[] types = WheelTypeUtility.GetAllTypes();
        float buttonWidth = (width - 64f) / 3f;
        for (int i = 0; i < types.Length; i++)
        {
            int column = i % 3;
            int row = i / 3;
            Rect buttonRect = new Rect(
                panel.x + 24f + column * (buttonWidth + 8f),
                panel.y + 88f + row * 42f,
                buttonWidth,
                34f);

            string caption = types[i] == machine.ConfiguredWheelType
                ? types[i] + "  ✓"
                : types[i];

            if (GUI.Button(buttonRect, caption, buttonStyle))
                machine.SetConfiguredWheelType(types[i]);
        }

        GUI.Label(new Rect(panel.x + 24f, panel.y + 180f, width - 48f, 24f),
            "Дозволене кокіле: " + machine.ConfiguredKokile, bodyStyle);

        string[] kokileTypes = WheelTypeUtility.GetAllKokileTypes();
        float kokileButtonWidth = (width - 64f) / 4f;
        for (int i = 0; i < kokileTypes.Length; i++)
        {
            Rect buttonRect = new Rect(
                panel.x + 24f + i * (kokileButtonWidth + 8f),
                panel.y + 210f,
                kokileButtonWidth,
                36f);

            string caption = kokileTypes[i] == machine.ConfiguredKokile
                ? kokileTypes[i] + "  ✓"
                : kokileTypes[i];

            if (GUI.Button(buttonRect, caption, buttonStyle))
                machine.SetConfiguredKokile(kokileTypes[i]);
        }

        PrototypeOilTank oilTank = machine.GetComponent<PrototypeMachine>() != null
            ? (machine.gameObject.name == "Boundary North"
                ? GameObject.Find("North Machine Oil Tank")?.GetComponent<PrototypeOilTank>()
                : GameObject.Find("South Machine Oil Tank")?.GetComponent<PrototypeOilTank>())
            : null;

        string status = machine.IsChipBinFull
            ? "ПОМИЛКА: контейнер металевої стружки заповнений. Очистіть його лопатою, щоб запустити машину."
            : oilTank == null || !oilTank.HasOil
                ? "ПОМИЛКА: недостатньо масла. Виберіть лійку у слоті 2 та заправте бачок."
            : machine.IsWorking ? "Машина зараз працює." :
            machine.IsComplete ? "Спочатку заберіть колесо з машини." :
            machine.HasWheel ? "Налаштування можна змінити до запуску машини." :
            "Невідповідний тип колеса або кокіле автоматично дає брак.";
        GUI.Label(new Rect(panel.x + 24f, panel.y + 260f, width - 48f, 58f),
            status, bodyStyle);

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
        bodyStyle.normal.textColor = Color.black;
    }

    private void Close()
    {
        windowOpen = false;
        activeBoard = null;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}