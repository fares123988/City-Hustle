
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;

public class GenerateBuildings
{
    [MenuItem("Tools/City Hustle/Generate Buildings")]
    public static void Generate()
    {
        GameObject roads = GameObject.Find("Roads");

        if (roads == null)
        {
            Debug.LogError("Roads group not found.");
            return;
        }

        if (GameObject.Find("Generated Buildings") != null)
        {
            Debug.LogWarning("Buildings already generated.");
            return;
        }

        List<Bounds> vertical = new List<Bounds>();
        List<Bounds> horizontal = new List<Bounds>();
        List<Bounds> occupied = new List<Bounds>();

        foreach (MeshRenderer road in
            roads.GetComponentsInChildren<MeshRenderer>())
        {
            Bounds b = road.bounds;

            if (b.size.z > b.size.x)
                vertical.Add(b);
            else
                horizontal.Add(b);
        }

        vertical.Sort((a, b) =>
            a.center.x.CompareTo(b.center.x));

        horizontal.Sort((a, b) =>
            a.center.z.CompareTo(b.center.z));

        // Protect existing buildings and important objects.
        foreach (Renderer r in
            Object.FindObjectsOfType<Renderer>())
        {
            string name = r.gameObject.name.ToLower();

            if (name.StartsWith("building") ||
                name.StartsWith("warehouse") ||
                name == "green marker" ||
                name == "goal" ||
                name == "player" ||
                name == "police")
            {
                occupied.Add(r.bounds);
            }
        }

        Material[] walls =
        {
            MakeMaterial("ConcreteGray",
                new Color32(174, 181, 187, 255)),

            MakeMaterial("Sandstone",
                new Color32(195, 175, 147, 255)),

            MakeMaterial("BrickRed",
                new Color32(157, 92, 79, 255)),

            MakeMaterial("SlateBlue",
                new Color32(110, 133, 151, 255))
        };

        Material glass = MakeMaterial("BuildingGlass",
            new Color32(39, 65, 85, 255));

        Material roof = MakeMaterial("BuildingRoof",
            new Color32(76, 83, 90, 255));

        GameObject group =
            new GameObject("Generated Buildings");

        Undo.RegisterCreatedObjectUndo(group, "Buildings");

        System.Random random = new System.Random(42);

        int count = 0;

        for (int x = 0; x < vertical.Count - 1; x++)
        {
            for (int z = 0; z < horizontal.Count - 1; z++)
            {
                // Leave some blocks empty.
                if (random.NextDouble() > 0.40)
                    continue;

                float minX = vertical[x].max.x + 1f;
                float maxX = vertical[x + 1].min.x - 1f;

                float minZ = horizontal[z].max.z + 1f;
                float maxZ = horizontal[z + 1].min.z - 1f;

                if (maxX - minX < 6f ||
                    maxZ - minZ < 6f)
                    continue;

                float width = Mathf.Min(8f, maxX - minX);
                float depth = Mathf.Min(8f, maxZ - minZ);
                float height = random.Next(5, 14);

                Vector3 center = new Vector3(
                    (minX + maxX) / 2f,
                    0,
                    (minZ + maxZ) / 2f);

                Bounds area = new Bounds(
                    center + Vector3.up * height / 2f,
                    new Vector3(width + 1f,
                        height, depth + 1f));

                bool blocked = false;

                foreach (Bounds b in occupied)
                {
                    if (area.Intersects(b))
                    {
                        blocked = true;
                        break;
                    }
                }

                if (blocked)
                    continue;

                GameObject building = new GameObject(
                    "City Building " + count);

                building.transform.SetParent(group.transform);
                building.transform.position = center;

                Undo.RegisterCreatedObjectUndo(
                    building, "City Building");

                Material wall =
                    walls[random.Next(walls.Length)];

                // Main building with collider.
                Part(building, "Body",
                    new Vector3(0, height / 2f, 0),
                    new Vector3(width, height, depth),
                    wall, true);

                // Roof.
                Part(building, "Roof",
                    new Vector3(0, height + 0.15f, 0),
                    new Vector3(width + 0.3f, 0.3f,
                        depth + 0.3f),
                    roof, false);

                // Rooftop equipment.
                Part(building, "Roof Unit",
                    new Vector3(0, height + 0.65f, 0),
                    new Vector3(2f, 0.7f, 1.5f),
                    wall, false);

                // Windows on all four sides.
                for (float y = 2f; y < height - 1f; y += 3f)
                {
                    Part(building, "Front Windows",
                        new Vector3(0, y, depth / 2f + 0.03f),
                        new Vector3(width * 0.7f, 0.9f, 0.08f),
                        glass, false);

                    Part(building, "Back Windows",
                        new Vector3(0, y, -depth / 2f - 0.03f),
                        new Vector3(width * 0.7f, 0.9f, 0.08f),
                        glass, false);

                    Part(building, "Left Windows",
                        new Vector3(-width / 2f - 0.03f, y, 0),
                        new Vector3(0.08f, 0.9f, depth * 0.7f),
                        glass, false);

                    Part(building, "Right Windows",
                        new Vector3(width / 2f + 0.03f, y, 0),
                        new Vector3(0.08f, 0.9f, depth * 0.7f),
                        glass, false);
                }

                occupied.Add(area);
                count++;
            }
        }

        EditorSceneManager.MarkSceneDirty(group.scene);
        AssetDatabase.SaveAssets();

        Debug.Log("Created " + count + " buildings!");
    }

    static void Part(GameObject parent, string name,
        Vector3 position, Vector3 scale,
        Material material, bool collider)
    {
        GameObject obj =
            GameObject.CreatePrimitive(PrimitiveType.Cube);

        obj.name = name;
        obj.transform.SetParent(parent.transform, false);
        obj.transform.localPosition = position;
        obj.transform.localScale = scale;

        obj.GetComponent<Renderer>().sharedMaterial = material;

        if (!collider)
            Object.DestroyImmediate(
                obj.GetComponent<BoxCollider>());

        Undo.RegisterCreatedObjectUndo(obj, "Building Part");
    }

    static Material MakeMaterial(string name, Color color)
    {
        string path = "Assets/Materials/" + name + ".mat";

        Material existing =
            AssetDatabase.LoadAssetAtPath<Material>(path);

        if (existing != null)
            return existing;

        Shader shader =
            Shader.Find("Universal Render Pipeline/Lit");

        if (shader == null)
            shader = Shader.Find("Standard");

        Material material = new Material(shader);
        material.color = color;

        AssetDatabase.CreateAsset(material, path);

        return material;
    }
}
