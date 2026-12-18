using UnityEngine;

public class WarehouseNavigation : MonoBehaviour
{
    public Transform player;
    public Transform warehouse;

    private Texture2D arrowTexture;

    private Color panelColor =
        new Color32(20, 32, 42, 255);

    private Color arrowColor = Color.green;

    void Start()
    {
        arrowTexture = new Texture2D(
            64, 64, TextureFormat.RGBA32, false);

        arrowTexture.filterMode = FilterMode.Bilinear;
        arrowTexture.wrapMode = TextureWrapMode.Clamp;

        for (int y = 0; y < 64; y++)
        {
            for (int x = 0; x < 64; x++)
            {
                bool head = y >= 32 &&
                    Mathf.Abs(x - 32) <= 63 - y;

                bool stem = y < 32 &&
                    Mathf.Abs(x - 32) <= 9;

                arrowTexture.SetPixel(x, y,
                    head || stem
                    ? arrowColor : Color.clear);
            }
        }

        arrowTexture.Apply();
    }

    void OnGUI()
    {
        if (GameManager.Instance == null ||
            !GameManager.Instance.IsPlaying ||
            player == null ||
            warehouse == null ||
            Camera.main == null ||
            arrowTexture == null)
            return;

        Vector3 direction =
            warehouse.position - player.position;

        direction.y = 0;

        float distance = direction.magnitude;

        Vector3 screenDirection =
            Camera.main.transform.InverseTransformDirection(
                direction);

        float angle = Mathf.Atan2(
            screenDirection.x,
            screenDirection.y) * Mathf.Rad2Deg;

        Matrix4x4 oldMatrix = GUI.matrix;
        Color oldColor = GUI.color;

        float hudScale = Mathf.Min(
            Screen.width / 800f,
            Screen.height / 450f);

        GUI.matrix = Matrix4x4.Scale(
            new Vector3(hudScale, hudScale, 1f));

        float centerX =
            Screen.width / hudScale / 2f;

        // Background panel
        GUI.color = panelColor;

        GUI.DrawTexture(
            new Rect(centerX - 77, 12, 154, 80),
            Texture2D.whiteTexture);

        GUI.color = Color.white;

        // Warehouse title
        GUIStyle titleStyle =
            new GUIStyle(GUI.skin.label);

        titleStyle.fontSize = 14;
        titleStyle.fontStyle = FontStyle.Bold;
        titleStyle.alignment = TextAnchor.MiddleCenter;
        titleStyle.normal.textColor = Color.white;

        GUI.Label(
            new Rect(centerX - 75, 15, 150, 21),
            "WAREHOUSE",
            titleStyle);

        // Distance
        GUIStyle distanceStyle =
            new GUIStyle(GUI.skin.label);

        distanceStyle.fontSize = 12;
        distanceStyle.alignment = TextAnchor.MiddleCenter;
        distanceStyle.normal.textColor = Color.white;

        GUI.Label(
            new Rect(centerX - 75, 34, 150, 19),
            Mathf.RoundToInt(distance) + " m away",
            distanceStyle);

        // Rotate and draw navigation arrow
        Vector3 pivot = new Vector3(centerX, 70, 0);

        Matrix4x4 arrowMatrix = GUI.matrix;

        GUI.matrix = arrowMatrix
            * Matrix4x4.Translate(pivot)
            * Matrix4x4.Rotate(
                Quaternion.Euler(0, 0, angle))
            * Matrix4x4.Translate(-pivot);

        GUI.DrawTexture(
            new Rect(centerX - 18, 52, 36, 36),
            arrowTexture);

        GUI.matrix = oldMatrix;
        GUI.color = oldColor;
    }

    void OnDestroy()
    {
        if (arrowTexture != null)
            Destroy(arrowTexture);
    }
}