
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private bool mainMenu = true;
    private bool paused;
    private bool won;

    public bool IsPlaying
    {
        get { return !mainMenu && !paused && !won; }
    }

    private Color green = new Color32(116, 237, 172, 255);
    private Color dark = new Color32(11, 17, 25, 255);
    private Color panel = new Color32(20, 32, 42, 255);
    private Color muted = new Color32(177, 189, 201, 255);

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        mainMenu = PlayerPrefs.GetInt("RestartGame", 0) == 0;
        PlayerPrefs.DeleteKey("RestartGame");
        Time.timeScale = mainMenu ? 0f : 1f;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)
            && !mainMenu && !won)
        {
            paused = !paused;
            Time.timeScale = paused ? 0f : 1f;
        }
    }

    public void RestartGame()
    {
        PlayerPrefs.SetInt("RestartGame", 1);
        Time.timeScale = 1f;
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name);
    }

    public void WinGame()
    {
        won = true;
        Time.timeScale = 0f;
    }

    void DrawBox(Rect rect, Color color)
    {
        GUI.color = color;
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = Color.white;
    }

    void DrawText(Rect rect, string message, int size,
        Color color, bool bold = false, bool center = false)
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);

        style.fontSize = size;
        style.wordWrap = true;
        style.fontStyle = bold ?
            FontStyle.Bold : FontStyle.Normal;
        style.normal.textColor = color;

        style.alignment = center ?
            TextAnchor.MiddleCenter : TextAnchor.MiddleLeft;

        GUI.Label(rect, message, style);
    }

    bool MenuButton(Rect rect, string message, bool primary)
    {
        Color color = primary ? green : panel;

        if (rect.Contains(Event.current.mousePosition))
        {
            color = primary ?
                new Color32(155, 255, 200, 255) :
                new Color32(45, 63, 78, 255);
        }

        DrawBox(rect, color);

        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 20;
        style.fontStyle = FontStyle.Bold;
        style.alignment = TextAnchor.MiddleLeft;
        style.padding = new RectOffset(18, 10, 0, 0);

        Color textColor = primary ? dark : Color.white;

        style.normal.textColor = textColor;
        style.hover.textColor = textColor;
        style.active.textColor = textColor;
        style.focused.textColor = textColor;

        return GUI.Button(rect, message, style);
    }

    void OnGUI()
    {
        Matrix4x4 oldMatrix = GUI.matrix;

        if (!IsPlaying)
        {
            GUI.depth = -100;
            GUI.matrix = Matrix4x4.identity;

            DrawBox(new Rect(0, 0,
                Screen.width, Screen.height), dark);

            float scale = Mathf.Min(
                Screen.width / 800f,
                Screen.height / 450f);

            GUI.matrix = Matrix4x4.TRS(
                new Vector3(
                    (Screen.width - 800 * scale) / 2,
                    (Screen.height - 450 * scale) / 2, 0),
                Quaternion.identity,
                new Vector3(scale, scale, 1));

            // Header
            DrawText(new Rect(30, 15, 300, 30),
                "CITY HUSTLE", 16, green, true);

            DrawBox(new Rect(30, 60, 740, 1),
                new Color32(45, 57, 68, 255));

            // Left side
            string title1 = mainMenu ? "CITY" :
                won ? "MISSION" : "GAME";

            string title2 = mainMenu ? "HUSTLE" :
                won ? "COMPLETE!" : "PAUSED";

            DrawText(new Rect(30, 95, 430, 55),
                title1, 46, Color.white, true);

            DrawText(new Rect(30, 145, 430, 55),
                title2, 46, green, true);

            string message = mainMenu ?
                "Outrun the police. Deliver the money. Complete the mission." :
                won ? "You successfully delivered the money!" :
                "Your mission is waiting.";

            DrawText(new Rect(30, 205, 420, 50),
                message, 16, muted);

            string action = mainMenu ? "PLAY GAME" :
                won ? "PLAY AGAIN" : "RESUME";

            if (MenuButton(new Rect(30, 260, 420, 48),
                action, true))
            {
                if (won)
                    RestartGame();
                else
                {
                    mainMenu = false;
                    paused = false;
                    Time.timeScale = 1f;
                }
            }

            if (paused)
            {
                if (MenuButton(new Rect(30, 320, 205, 48),
                    "RESTART", false))
                    RestartGame();

                if (MenuButton(new Rect(245, 320, 205, 48),
                    "QUIT GAME", false))
                    Application.Quit();
            }
            else
            {
                if (MenuButton(new Rect(30, 320, 420, 48),
                    "QUIT GAME", false))
                    Application.Quit();
            }

            // Right mission panel
            DrawBox(new Rect(470, 85, 300, 290), panel);

            DrawText(new Rect(485, 95, 270, 35),
                "YOUR MISSION", 21, green, true);

            DrawText(new Rect(485, 145, 270, 30),
                "Drive the getaway car", 18, Color.white);

            DrawText(new Rect(485, 185, 270, 30),
                "Avoid the police", 18, Color.white);

            DrawText(new Rect(485, 225, 270, 30),
                "Reach the warehouse", 18, Color.white);

            DrawBox(new Rect(485, 270, 270, 1),
                new Color32(65, 80, 90, 255));

            DrawText(new Rect(485, 278, 270, 25),
                "CONTROLS", 16, muted);

            DrawText(new Rect(485, 310, 270, 25),
                "WASD - Drive", 17, Color.white);

            DrawText(new Rect(485, 340, 270, 25),
                "ESC - Pause", 17, Color.white);

            // Footer
            DrawBox(new Rect(30, 397, 740, 1),
                new Color32(45, 57, 68, 255));

            DrawText(new Rect(0, 405, 800, 30),
                "CITY HUSTLE  |  FINAL PROJECT",
                14, muted, false, true);
        }
        else
        {
            GUI.depth = 0;

            float hudScale = Mathf.Min(
                Screen.width / 800f,
                Screen.height / 450f);

            GUI.matrix = Matrix4x4.Scale(
                new Vector3(hudScale, hudScale, 1f));

            // Compact mission panel
            DrawBox(new Rect(12, 12, 180, 54), panel);

            DrawText(new Rect(20, 16, 164, 22),
                "DELIVER THE MONEY", 13, green, true);

            DrawText(new Rect(20, 39, 164, 20),
                "ESC - Pause", 12, Color.white);
        }

        GUI.matrix = oldMatrix;
    }
}
