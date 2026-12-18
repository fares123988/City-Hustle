using UnityEngine;
using UnityEditor;

public class GenerateStreetFixtures
{
    private static Material metal;
    private static Material black;
    private static Material white;
    private static Material red;
    private static Material green;
    private static Material darkRed;
    private static Material darkGreen;
    private static Material darkYellow;

    [MenuItem("Tools/City Hustle/Generate Street Fixtures")]
    public static void Generate()
    {
        GameObject sidewalks =
            GameObject.Find("Generated Sidewalks");

        if (sidewalks == null)
        {
            Debug.LogError("Generate sidewalks first.");
            return;
        }

        GameObject old =
            GameObject.Find("Generated Street Fixtures");

        if (old != null)
            Undo.DestroyObjectImmediate(old);

        GameObject parent =
            new GameObject("Generated Street Fixtures");

        Undo.RegisterCreatedObjectUndo(parent, "Generate Fixtures");

        metal = MakeMaterial("StreetMetal", "#757D85");
        black = MakeMaterial("StreetBlack", "#20252A");
        white = MakeMaterial("StreetLamp", "#FFF2C1");

        red = MakeMaterial("TrafficRed", "#FF3030");
        green = MakeMaterial("TrafficGreen", "#20E850");

        darkRed = MakeMaterial("TrafficDarkRed", "#592020");
        darkGreen = MakeMaterial("TrafficDarkGreen", "#19482A");
        darkYellow = MakeMaterial("TrafficDarkYellow", "#66521C");

        int streetlights = 0;
        int trafficLights = 0;

        for (int i = 0; i < sidewalks.transform.childCount; i += 4)
        {
            Transform sidewalk = sidewalks.transform.GetChild(i);

            Renderer renderer = sidewalk.GetComponent<Renderer>();

            if (renderer == null)
                continue;

            Bounds b = renderer.bounds;
            int block = i / 4;

            Vector3 lampPosition = new Vector3(
                b.center.x,
                b.max.y,
                b.center.z
            );

            Vector3 signalPosition = new Vector3(
                b.min.x + 0.5f,
                b.max.y,
                b.center.z
            );

            if (block % 2 == 0 && IsClear(lampPosition))
            {
                CreateStreetlight(parent.transform, lampPosition);
                streetlights++;
            }

            if (block % 3 == 0 && IsClear(signalPosition))
            {
                CreateTrafficLight(parent.transform, signalPosition);
                trafficLights++;
            }
        }

        Selection.activeGameObject = parent;

        Debug.Log("Created " + streetlights +
                  " streetlights and " + trafficLights +
                  " traffic lights!");
    }

    private static void CreateStreetlight(
        Transform parent, Vector3 position)
    {
        Transform lamp = CreateGroup(
            "Streetlight", parent, position);

        Piece(lamp, "Base",
            new Vector3(0, 0.1f, 0),
            new Vector3(0.45f, 0.2f, 0.45f), black);

        Piece(lamp, "Pole",
            new Vector3(0, 2f, 0),
            new Vector3(0.16f, 4f, 0.16f), metal);

        Piece(lamp, "Arm",
            new Vector3(0, 4f, -0.45f),
            new Vector3(0.16f, 0.16f, 0.9f), metal);

        Piece(lamp, "Lamp Housing",
            new Vector3(0, 3.95f, -0.9f),
            new Vector3(0.55f, 0.22f, 0.7f), black);

        Piece(lamp, "Lamp Surface",
            new Vector3(0, 3.82f, -0.9f),
            new Vector3(0.4f, 0.06f, 0.55f), white);
    }

    private static void CreateTrafficLight(
        Transform parent, Vector3 position)
    {
        Transform signal = CreateGroup(
            "Traffic Light", parent, position);

        Piece(signal, "Pole",
            new Vector3(0, 1.7f, 0),
            new Vector3(0.18f, 3.4f, 0.18f), metal);

        Transform first = CreateGroup(
            "Red Signal", signal,
            new Vector3(0, 3.25f, -0.28f));

        CreateSignalHead(first, true);

        Transform second = CreateGroup(
            "Green Signal", signal,
            new Vector3(-0.28f, 3.25f, 0));

        second.localRotation = Quaternion.Euler(0, 90, 0);

        CreateSignalHead(second, false);
    }

    private static void CreateSignalHead(
        Transform parent, bool isRed)
    {
        Piece(parent, "Housing",
            Vector3.zero,
            new Vector3(0.55f, 1.15f, 0.35f), black);

        Piece(parent, "Red Light",
            new Vector3(0, 0.35f, -0.2f),
            new Vector3(0.3f, 0.25f, 0.08f),
            isRed ? red : darkRed);

        Piece(parent, "Yellow Light",
            new Vector3(0, 0, -0.2f),
            new Vector3(0.3f, 0.25f, 0.08f),
            darkYellow);

        Piece(parent, "Green Light",
            new Vector3(0, -0.35f, -0.2f),
            new Vector3(0.3f, 0.25f, 0.08f),
            isRed ? darkGreen : green);
    }

    private static Transform CreateGroup(
        string name, Transform parent, Vector3 position)
    {
        GameObject group = new GameObject(name);

        group.transform.SetParent(parent, false);
        group.transform.localPosition = position;

        Undo.RegisterCreatedObjectUndo(group, "Create Fixture");

        return group.transform;
    }

    private static void Piece(
        Transform parent, string name,
        Vector3 position, Vector3 scale, Material material)
    {
        GameObject obj =
            GameObject.CreatePrimitive(PrimitiveType.Cube);

        obj.name = name;
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = position;
        obj.transform.localScale = scale;

        obj.GetComponent<Renderer>().sharedMaterial = material;

        Object.DestroyImmediate(obj.GetComponent<Collider>());

        Undo.RegisterCreatedObjectUndo(obj, "Create Fixture");
    }

    private static Material MakeMaterial(string name, string hex)
    {
        string path = "Assets/Materials/" + name + ".mat";

        Material material =
            AssetDatabase.LoadAssetAtPath<Material>(path);

        if (material != null)
            return material;

        Shader shader = Shader.Find("Universal Render Pipeline/Lit");

        if (shader == null)
            shader = Shader.Find("Standard");

        material = new Material(shader);

        Color color;

        if (ColorUtility.TryParseHtmlString(hex, out color))
            material.color = color;

        AssetDatabase.CreateAsset(material, path);
        AssetDatabase.SaveAssets();

        return material;
    }

    private static bool IsClear(Vector3 position)
    {
        GameObject player = GameObject.Find("Player");
        GameObject marker = GameObject.Find("Green Marker");

        if (player != null &&
            Vector3.Distance(position, player.transform.position) < 5f)
            return false;

        if (marker != null &&
            Vector3.Distance(position, marker.transform.position) < 12f)
            return false;

        return true;
    }
}