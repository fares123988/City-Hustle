
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;

public class GenerateScenery
{
    [MenuItem("Tools/City Hustle/Generate Scenery")]
    public static void Generate()
    {
        GameObject roads = GameObject.Find("Roads");

        if (roads == null)
        {
            Debug.LogError("Roads group not found.");
            return;
        }

        if (GameObject.Find("Generated Parks") != null)
        {
            Debug.LogWarning("Scenery already generated.");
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

        GameObject buildings =
            GameObject.Find("Generated Buildings");

        // Protect buildings, cars and the warehouse.
        foreach (Renderer r in
            Object.FindObjectsOfType<Renderer>())
        {
            string name = r.gameObject.name.ToLower();

            bool generatedBuilding = buildings != null &&
                r.transform.IsChildOf(buildings.transform);

            if (generatedBuilding ||
                name.StartsWith("building") ||
                name.StartsWith("warehouse") ||
                name == "green marker" ||
                name == "goal" ||
                name == "player" ||
                name == "police")
            {
                occupied.Add(r.bounds);
            }
        }

        Material trunk = MakeMaterial("TreeTrunk",
            new Color32(116, 81, 58, 255));

        Material leaves = MakeMaterial("TreeLeaves",
            new Color32(53, 107, 56, 255));

        Material bush = MakeMaterial("BushGreen",
            new Color32(77, 135, 65, 255));

        Material rock = MakeMaterial("RockGray",
            new Color32(132, 137, 140, 255));

        Material wood = MakeMaterial("BenchWood",
            new Color32(158, 110, 66, 255));

        Material metal = MakeMaterial("BenchMetal",
            new Color32(45, 48, 52, 255));

        GameObject group =
            new GameObject("Generated Parks");

        Undo.RegisterCreatedObjectUndo(group, "Parks");

        System.Random random = new System.Random(25);

        int count = 0;

        for (int x = 0; x < vertical.Count - 1; x++)
        {
            for (int z = 0; z < horizontal.Count - 1; z++)
            {
               
               

                float minX = vertical[x].max.x + 1f;
                float maxX = vertical[x + 1].min.x - 1f;

                float minZ = horizontal[z].max.z + 1f;
                float maxZ = horizontal[z + 1].min.z - 1f;

                if (maxX - minX < 9f ||
                    maxZ - minZ < 9f)
                    continue;

                Vector3 center = new Vector3(
                    (minX + maxX) / 2f, 0,
                    (minZ + maxZ) / 2f);

                bool blocked = false;

                foreach (Bounds b in occupied)
                {
                    if (b.max.x > minX &&
                        b.min.x < maxX &&
                        b.max.z > minZ &&
                        b.min.z < maxZ)
                    {
                        blocked = true;
                        break;
                    }
                }

                if (blocked)
                    continue;

                GameObject park =
                    new GameObject("Park " + count);

                park.transform.SetParent(group.transform);
                park.transform.position = center;
                park.transform.rotation =
    Quaternion.Euler(0, 90 * (count % 4), 0);

                Undo.RegisterCreatedObjectUndo(
                    park, "Park");

                // Two trees.
                Tree(park, new Vector3(-2.5f, 0, 2.5f),
                    trunk, leaves);

                Tree(park, new Vector3(2.5f, 0, 2.5f),
                    trunk, leaves);

                // Bushes.
                Part(park, "Bush", PrimitiveType.Sphere,
                    new Vector3(-3, 0.65f, -2),
                    new Vector3(1.8f, 1.3f, 1.5f), bush);

                Part(park, "Bush", PrimitiveType.Sphere,
                    new Vector3(3, 0.55f, -1.5f),
                    new Vector3(1.5f, 1.1f, 1.5f), bush);

                // Rocks.
                Part(park, "Rock", PrimitiveType.Sphere,
                    new Vector3(-3, 0.25f, 0),
                    new Vector3(1.2f, 0.5f, 0.9f), rock);

                Part(park, "Small Rock", PrimitiveType.Sphere,
                    new Vector3(3, 0.2f, 0),
                    new Vector3(0.7f, 0.4f, 0.8f), rock);

                // Park bench.
                Bench(park, new Vector3(0, 0, -2.5f),
                    wood, metal);

                count++;
            }
        }

        EditorSceneManager.MarkSceneDirty(group.scene);
        AssetDatabase.SaveAssets();

        Debug.Log("Created " + count + " parks!");
    }

    static void Tree(GameObject parent, Vector3 p,
        Material trunk, Material leaves)
    {
        Part(parent, "Tree Trunk", PrimitiveType.Cylinder,
            p + new Vector3(0, 1, 0),
            new Vector3(0.4f, 1f, 0.4f), trunk);

        Part(parent, "Tree Leaves", PrimitiveType.Sphere,
            p + new Vector3(0, 2.8f, 0),
            new Vector3(2.8f, 2.8f, 2.8f), leaves);
    }

    static void Bench(GameObject parent, Vector3 p,
        Material wood, Material metal)
    {
        Part(parent, "Bench Seat", PrimitiveType.Cube,
            p + new Vector3(0, 0.65f, 0),
            new Vector3(2.2f, 0.15f, 0.65f), wood);

        Part(parent, "Bench Back", PrimitiveType.Cube,
            p + new Vector3(0, 1.05f, 0.27f),
            new Vector3(2.2f, 0.65f, 0.12f), wood);

        Part(parent, "Bench Left Leg", PrimitiveType.Cube,
            p + new Vector3(-0.8f, 0.3f, 0),
            new Vector3(0.15f, 0.6f, 0.5f), metal);

        Part(parent, "Bench Right Leg", PrimitiveType.Cube,
            p + new Vector3(0.8f, 0.3f, 0),
            new Vector3(0.15f, 0.6f, 0.5f), metal);
    }

    static void Part(GameObject parent, string name,
        PrimitiveType type, Vector3 position,
        Vector3 scale, Material material)
    {
        GameObject obj = GameObject.CreatePrimitive(type);

        obj.name = name;
        obj.transform.SetParent(parent.transform, false);
        obj.transform.localPosition = position;
        obj.transform.localScale = scale;

        obj.GetComponent<Renderer>().sharedMaterial =
            material;

        Collider collider = obj.GetComponent<Collider>();

        if (collider != null)
            Object.DestroyImmediate(collider);

        Undo.RegisterCreatedObjectUndo(obj, "Scenery");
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
