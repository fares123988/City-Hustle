using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class GenerateSidewalks
{
    private const float sidewalkWidth = 1.2f;
    private const float sidewalkHeight = 0.08f;

    [MenuItem("Tools/City Hustle/Generate Sidewalks")]
    public static void Generate()
    {
        GameObject roads = GameObject.Find("Roads");

        if (roads == null)
        {
            Debug.LogError("Could not find the Roads object.");
            return;
        }

        List<Bounds> horizontal = new List<Bounds>();
        List<Bounds> vertical = new List<Bounds>();

        foreach (Transform road in roads.transform)
        {
            Renderer renderer = road.GetComponent<Renderer>();

            if (renderer == null)
                continue;

            Bounds bounds = renderer.bounds;

            if (bounds.size.x > bounds.size.z * 2f)
                horizontal.Add(bounds);
            else if (bounds.size.z > bounds.size.x * 2f)
                vertical.Add(bounds);
        }

        horizontal.Sort((a, b) =>
            a.center.z.CompareTo(b.center.z));

        vertical.Sort((a, b) =>
            a.center.x.CompareTo(b.center.x));

        if (horizontal.Count < 2 || vertical.Count < 2)
        {
            Debug.LogError("Not enough roads to generate sidewalks.");
            return;
        }

        GameObject old = GameObject.Find("Generated Sidewalks");

        if (old != null)
            Undo.DestroyObjectImmediate(old);

        GameObject parent = new GameObject("Generated Sidewalks");

        Undo.RegisterCreatedObjectUndo(parent, "Generate Sidewalks");

        Material material = AssetDatabase.LoadAssetAtPath<Material>(
            "Assets/Materials/SidewalkMaterial.mat");

        if (material == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");

            if (shader == null)
                shader = Shader.Find("Standard");

            material = new Material(shader);
            material.color = new Color32(175, 178, 180, 255);

            AssetDatabase.CreateAsset(
                material,
                "Assets/Materials/SidewalkMaterial.mat");

            AssetDatabase.SaveAssets();
        }

        int count = 0;

        for (int x = 0; x < vertical.Count - 1; x++)
        {
            for (int z = 0; z < horizontal.Count - 1; z++)
            {
                Bounds left = vertical[x];
                Bounds right = vertical[x + 1];
                Bounds bottom = horizontal[z];
                Bounds top = horizontal[z + 1];

                float minX = left.max.x;
                float maxX = right.min.x;
                float minZ = bottom.max.z;
                float maxZ = top.min.z;

                float width = maxX - minX;
                float depth = maxZ - minZ;

                if (width < 3f || depth < 3f)
                    continue;

                // Only create sidewalks inside complete city blocks.
                if (left.min.z > minZ || left.max.z < maxZ ||
                    right.min.z > minZ || right.max.z < maxZ ||
                    bottom.min.x > minX || bottom.max.x < maxX ||
                    top.min.x > minX || top.max.x < maxX)
                    continue;

                float centerX = (minX + maxX) / 2f;
                float centerZ = (minZ + maxZ) / 2f;

                float y = Mathf.Max(
                    left.max.y, right.max.y,
                    bottom.max.y, top.max.y
                ) + 0.02f;

                float s = sidewalkWidth;

                CreateSidewalk(parent.transform, material,
                    new Vector3(centerX, y, minZ + s / 2f),
                    new Vector3(width, sidewalkHeight, s));

                CreateSidewalk(parent.transform, material,
                    new Vector3(centerX, y, maxZ - s / 2f),
                    new Vector3(width, sidewalkHeight, s));

                CreateSidewalk(parent.transform, material,
                    new Vector3(minX + s / 2f, y, centerZ),
                    new Vector3(s, sidewalkHeight, depth - s * 2f));

                CreateSidewalk(parent.transform, material,
                    new Vector3(maxX - s / 2f, y, centerZ),
                    new Vector3(s, sidewalkHeight, depth - s * 2f));

                count += 4;
            }
        }

        Selection.activeGameObject = parent;

        Debug.Log("Created " + count + " sidewalks!");
    }

    private static void CreateSidewalk(
        Transform parent,
        Material material,
        Vector3 position,
        Vector3 scale)
    {
        GameObject sidewalk =
            GameObject.CreatePrimitive(PrimitiveType.Cube);

        sidewalk.name = "Sidewalk";
        sidewalk.transform.SetParent(parent);
        sidewalk.transform.position = position;
        sidewalk.transform.localScale = scale;

        sidewalk.GetComponent<Renderer>().sharedMaterial = material;

        // Visual only, so sidewalks don't affect driving.
        Object.DestroyImmediate(sidewalk.GetComponent<Collider>());

        Undo.RegisterCreatedObjectUndo(sidewalk, "Create Sidewalk");
    }
}