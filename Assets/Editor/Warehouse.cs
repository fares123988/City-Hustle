using UnityEngine;
using UnityEditor;

public class ImproveWarehouse
{
    [MenuItem("Tools/City Hustle/Improve Warehouse")]
    public static void Generate()
    {
        GameObject roof = GameObject.Find("WarehouseRoof");

        GameObject frontLeft =
            GameObject.Find("WarehouseFrontLeft");

        GameObject frontRight =
            GameObject.Find("WarehouseFrontRight");

        if (roof == null ||
            frontLeft == null ||
            frontRight == null)
        {
            Debug.LogError("Warehouse objects not found.");
            return;
        }

        GameObject old =
            GameObject.Find("Generated Warehouse Details");

        if (old != null)
            Undo.DestroyObjectImmediate(old);

        GameObject parent =
            new GameObject("Generated Warehouse Details");

        Undo.RegisterCreatedObjectUndo(
            parent, "Improve Warehouse");

        // Create materials
        Material wallMaterial =
            MakeMaterial("WarehouseWalls", "#65747D");

        Material roofMaterial =
            MakeMaterial("WarehouseRoofDark", "#303C44");

        Material metalMaterial =
            MakeMaterial("WarehouseMetal", "#26343C");

        Material glassMaterial =
            MakeMaterial("WarehouseGlass", "#223D4D");

        Material glowMaterial =
            MakeMaterial("WarehouseGreenGlow", "#38FF74");

        glowMaterial.EnableKeyword("_EMISSION");

        glowMaterial.SetColor(
            "_EmissionColor",
            new Color(0.1f, 1f, 0.3f) * 3f);

        EditorUtility.SetDirty(glowMaterial);

        // Improve existing walls
        string[] walls =
        {
            "WarehouseLeft",
            "WarehouseRight",
            "WarehouseBack",
            "WarehouseFrontLeft",
            "WarehouseFrontRight"
        };

        foreach (string wallName in walls)
        {
            GameObject wall = GameObject.Find(wallName);

            if (wall != null)
                ApplyMaterial(wall, wallMaterial);
        }

        ApplyMaterial(roof, roofMaterial);

        Bounds roofBounds =
            roof.GetComponent<Renderer>().bounds;

        Bounds left =
            frontLeft.GetComponent<Renderer>().bounds;

        Bounds right =
            frontRight.GetComponent<Renderer>().bounds;

        // Ensure left and right are correctly ordered.
        if (left.center.x > right.center.x)
        {
            Bounds temp = left;
            left = right;
            right = temp;
        }

        float frontZ =
            Mathf.Min(left.min.z, right.min.z) - 0.06f;

        // Glowing entrance indicators
        CreatePiece(
            parent.transform,
            "Left Entrance Glow",
            new Vector3(
                left.max.x - 0.2f,
                left.center.y,
                frontZ),
            new Vector3(
                0.3f,
                left.size.y * 0.85f,
                0.12f),
            glowMaterial);

        CreatePiece(
            parent.transform,
            "Right Entrance Glow",
            new Vector3(
                right.min.x + 0.2f,
                right.center.y,
                frontZ),
            new Vector3(
                0.3f,
                right.size.y * 0.85f,
                0.12f),
            glowMaterial);

        // Industrial windows
        AddWallDetails(
            parent.transform,
            left,
            frontZ,
            glassMaterial,
            metalMaterial);

        AddWallDetails(
            parent.transform,
            right,
            frontZ,
            glassMaterial,
            metalMaterial);

        // Dark roof trim
        CreatePiece(
            parent.transform,
            "Front Roof Trim",
            new Vector3(
                roofBounds.center.x,
                roofBounds.center.y,
                roofBounds.min.z - 0.06f),
            new Vector3(
                roofBounds.size.x,
                0.35f,
                0.15f),
            metalMaterial);

        CreatePiece(
            parent.transform,
            "Back Roof Trim",
            new Vector3(
                roofBounds.center.x,
                roofBounds.center.y,
                roofBounds.max.z + 0.06f),
            new Vector3(
                roofBounds.size.x,
                0.35f,
                0.15f),
            metalMaterial);

        // Reposition the existing warehouse sign
        GameObject sign =
            GameObject.Find("WarehouseSign");

        if (sign != null)
        {
            Undo.RecordObject(
                sign.transform, "Position Warehouse Sign");

            sign.transform.position = new Vector3(
                roofBounds.center.x,
                roofBounds.max.y + 0.06f,
                roofBounds.center.z);

            sign.transform.rotation =
                Quaternion.Euler(90, 0, 0);
        }

        AssetDatabase.SaveAssets();

        Selection.activeGameObject = parent;

        Debug.Log("Warehouse improvements completed!");
    }

    private static void AddWallDetails(
        Transform parent,
        Bounds wall,
        float frontZ,
        Material glass,
        Material metal)
    {
        // Window
        CreatePiece(
            parent,
            "Industrial Window",
            new Vector3(
                wall.center.x,
                wall.center.y + wall.size.y * 0.2f,
                frontZ),
            new Vector3(
                wall.size.x * 0.55f,
                1.1f,
                0.12f),
            glass);

        // Lower metal panel
        CreatePiece(
            parent,
            "Metal Wall Panel",
            new Vector3(
                wall.center.x,
                wall.min.y + 0.6f,
                frontZ),
            new Vector3(
                wall.size.x * 0.9f,
                0.7f,
                0.12f),
            metal);
    }

    private static void CreatePiece(
        Transform parent,
        string objectName,
        Vector3 position,
        Vector3 scale,
        Material material)
    {
        GameObject piece =
            GameObject.CreatePrimitive(PrimitiveType.Cube);

        piece.name = objectName;
        piece.transform.SetParent(parent);
        piece.transform.position = position;
        piece.transform.localScale = scale;

        piece.GetComponent<Renderer>().sharedMaterial =
            material;

        // Decoration only.
        // Do not block the player or police.
        Object.DestroyImmediate(
            piece.GetComponent<Collider>());

        Undo.RegisterCreatedObjectUndo(
            piece, "Warehouse Decoration");
    }

    private static void ApplyMaterial(
        GameObject obj,
        Material material)
    {
        Renderer renderer = obj.GetComponent<Renderer>();

        if (renderer != null)
        {
            Undo.RecordObject(renderer, "Warehouse Material");

            renderer.sharedMaterial = material;
        }
    }

    private static Material MakeMaterial(
        string name,
        string hex)
    {
        string path =
            "Assets/Materials/" + name + ".mat";

        Material material =
            AssetDatabase.LoadAssetAtPath<Material>(path);

        if (material != null)
            return material;

        Shader shader =
            Shader.Find("Universal Render Pipeline/Lit");

        if (shader == null)
            shader = Shader.Find("Standard");

        material = new Material(shader);

        Color color;

        if (ColorUtility.TryParseHtmlString(hex, out color))
            material.color = color;

        AssetDatabase.CreateAsset(material, path);

        return material;
    }
}