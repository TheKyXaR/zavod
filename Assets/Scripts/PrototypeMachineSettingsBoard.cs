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
    private int selectedVendorIndex;
    private int selectedModelIndex;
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
        float height = 430f;
        Rect panel = new Rect((Screen.width - width) * 0.5f,
            (Screen.height - height) * 0.5f, width, height);

        Color previousColor = GUI.color;
        if (machine.IsChipBinFull)
            GUI.color = new Color(1f, 0.48f, 0.48f);
        GUI.Box(panel, GUIContent.none);
        GUI.color = previousColor;

        GUI.Label(new Rect(panel.x + 24f, panel.y + 18f, width - 48f, 38f),
            "НАЛАШТУВАННЯ ЧПУ", titleStyle);
        string[] vendors = WheelTypeUtility.GetAllVendors();
        selectedVendorIndex = System.Array.IndexOf(vendors, machine.ConfiguredVendor);
        if (selectedVendorIndex < 0) selectedVendorIndex = 0;
        GUI.Label(new Rect(panel.x + 24f, panel.y + 60f, 130f, 26f), "Вендор:", bodyStyle);
        int newVendorIndex = GUI.SelectionGrid(
            new Rect(panel.x + 24f, panel.y + 86f, width - 48f, 54f),
            selectedVendorIndex, vendors, 3, buttonStyle);
        if (newVendorIndex != selectedVendorIndex)
        {
            selectedVendorIndex = newVendorIndex;
            machine.SetConfiguredVendor(vendors[selectedVendorIndex]);
            selectedModelIndex = 0;
        }

        string[] models = WheelTypeUtility.GetModels(machine.ConfiguredVendor);
        selectedModelIndex = System.Array.IndexOf(models, machine.ConfiguredModel);
        if (selectedModelIndex < 0) selectedModelIndex = 0;
        GUI.Label(new Rect(panel.x + 24f, panel.y + 148f, 130f, 24f), "Модель:", bodyStyle);
        int newModelIndex = GUI.SelectionGrid(
            new Rect(panel.x + 24f, panel.y + 174f, width - 48f, 54f),
            selectedModelIndex, models, Mathf.Min(6, Mathf.Max(1, models.Length)), buttonStyle);
        if (newModelIndex != selectedModelIndex)
        {
            selectedModelIndex = newModelIndex;
            machine.SetConfiguredModel(models[selectedModelIndex]);
        }

        GUI.Label(new Rect(panel.x + 24f, panel.y + 238f, width - 48f, 24f),
            "Дозволене кокіле: " + machine.ConfiguredKokile, bodyStyle);

        string[] kokileTypes = WheelTypeUtility.GetAllKokileTypes();
        float kokileButtonWidth = (width - 64f) / 4f;
        for (int i = 0; i < kokileTypes.Length; i++)
        {
            Rect buttonRect = new Rect(
                panel.x + 24f + i * (kokileButtonWidth + 8f),
                panel.y + 268f,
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
            "Невідповідний вендор, модель або кокіле автоматично дає брак.";
        GUI.Label(new Rect(panel.x + 24f, panel.y + 318f, width - 48f, 58f),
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