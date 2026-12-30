using UnityEngine;

/// <summary>
/// Small machine-mounted note plate with a persistent, non-fullscreen yellow note window.
/// </summary>
public sealed class MachineNoteBoard : MonoBehaviour
{
    private const string NoteKey = "Zavod.MachineNoteBoard.Note";
    private static MachineNoteBoard activeBoard;
    private static bool windowOpen;
    private static string noteText;

    private Renderer plateRenderer;
    private static GUIStyle panelStyle;
    private static GUIStyle headingStyle;
    private static GUIStyle textStyle;
    private static GUIStyle buttonStyle;

    public static bool IsWindowOpen => windowOpen;

    private void Awake()
    {
        plateRenderer = GetComponent<Renderer>();
        if (plateRenderer != null)
        {
            Material material = plateRenderer.material;
            Color yellow = new Color(1f, 0.78f, 0.12f);
            material.color = yellow;
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", yellow);
            if (material.HasProperty("_Color")) material.SetColor("_Color", yellow);
        }
    }

    public void Open()
    {
        if (windowOpen) return;
        activeBoard = this;
        noteText = PlayerPrefs.GetString(NoteKey, string.Empty);
        windowOpen = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Update()
    {
        if (windowOpen && Input.GetKeyDown(KeyCode.Escape))
            Close();
    }

    private void OnGUI()
    {
        if (!windowOpen || activeBoard != this) return;
        EnsureStyles();

        float width = Mathf.Min(760f, Screen.width - 40f);
        float height = Mathf.Min(500f, Screen.height - 40f);
        Rect panel = new Rect((Screen.width - width) * 0.5f,
            (Screen.height - height) * 0.5f, width, height);

        GUI.Box(panel, GUIContent.none, panelStyle);
        GUI.Label(new Rect(panel.x + 24f, panel.y + 18f, width - 80f, 38f),
            "НОТАТКИ МАШИНИ", headingStyle);
        GUI.Label(new Rect(panel.x + 24f, panel.y + 62f, width - 48f, 24f),
            "Запиши інформацію про машину або поточне завдання:", textStyle);

        noteText = GUI.TextArea(
            new Rect(panel.x + 24f, panel.y + 94f, width - 48f, height - 160f),
            noteText ?? string.Empty, textStyle);

        float buttonY = panel.y + height - 52f;
        if (GUI.Button(new Rect(panel.x + width - 246f, buttonY, 104f, 32f),
            "Зберегти", buttonStyle))
        {
            PlayerPrefs.SetString(NoteKey, noteText ?? string.Empty);
            PlayerPrefs.Save();
            Close();
        }

        if (GUI.Button(new Rect(panel.x + width - 128f, buttonY, 104f, 32f),
            "Закрити", buttonStyle))
            Close();
    }

    private static void EnsureStyles()
    {
        if (panelStyle != null) return;
        panelStyle = new GUIStyle(GUI.skin.box);
        panelStyle.normal.background = MakeTexture(new Color(1f, 0.78f, 0.12f, 0.98f));
        panelStyle.border = new RectOffset(12, 12, 12, 12);
        headingStyle = new GUIStyle(GUI.skin.label);
        headingStyle.fontSize = 24;
        headingStyle.fontStyle = FontStyle.Bold;
        headingStyle.normal.textColor = new Color(0.18f, 0.14f, 0.04f);
        textStyle = new GUIStyle(GUI.skin.textArea);
        textStyle.fontSize = 17;
        textStyle.wordWrap = true;
        textStyle.normal.textColor = new Color(0.12f, 0.12f, 0.12f);
        textStyle.normal.background = MakeTexture(new Color(1f, 0.96f, 0.78f));
        buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = 15;
        buttonStyle.fontStyle = FontStyle.Bold;
    }

    private static Texture2D MakeTexture(Color color)
    {
        Texture2D texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, color);
        texture.Apply();
        return texture;
    }

    private void Close()
    {
        PlayerPrefs.SetString(NoteKey, noteText ?? string.Empty);
        PlayerPrefs.Save();
        windowOpen = false;
        activeBoard = null;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}