using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class GenerateCrosswalks
{
    private static List<Vector3> vertices;
    private static List<int> triangles;

    [MenuItem("Tools/City Hustle/Generate Crosswalks")]
    public static void Generate()
    {
        GameObject roads = GameObject.Find("Roads");

        if (roads == null)
        {
            Debug.LogError("Could not find Roads.");
            return;
        }

        List<Bounds> horizontal = new List<Bounds>();
        List<Bounds> vertical = new List<Bounds>();

        foreach (Transform road in roads.transform)
        {
            Renderer renderer = road.GetComponent<Renderer>();

            if (renderer == null)
                continue;

            Bounds b = renderer.bounds;

            if (b.size.x > b.size.z * 2f)
                horizontal.Add(b);
            else if (b.size.z > b.size.x * 2f)
                vertical.Add(b);
        }

        horizontal.Sort((a, b) =>
            a.center.z.CompareTo(b.center.z));

        vertical.Sort((a, b) =>
            a.center.x.CompareTo(b.center.x));

        vertices = new List<Vector3>();
        triangles = new List<int>();

        int count = 0;

        for (int x = 0; x < vertical.Count; x++)
        {
            for (int z = 0; z < horizontal.Count; z++)
            {
                // Alternate intersections.
                bool isEdge =
                    x == 0 ||
                    z == 0 ||
                    x == vertical.Count - 1 ||
                    z == horizontal.Count - 1;

                if (!isEdge && (x + z) % 2 != 0)
                    continue;
                continue;

                Bounds v = vertical[x];
                Bounds h = horizontal[z];

                float centerX = v.center.x;
                float centerZ = h.center.z;

                if (centerX < h.min.x || centerX > h.max.x ||
                    centerZ < v.min.z || centerZ > v.max.z)
                    continue;

                float y = Mathf.Max(v.max.y, h.max.y) + 0.05f;

                float north = h.max.z + 1.1f;
                float south = h.min.z - 1.1f;
                float east = v.max.x + 1.1f;
                float west = v.min.x - 1.1f;

                if (north + 0.8f <= v.max.z)
                {
                    AddCrosswalk(centerX, north, y, v.size.x, true);
                    count++;
                }

                if (south - 0.8f >= v.min.z)
                {
                    AddCrosswalk(centerX, south, y, v.size.x, true);
                    count++;
                }

                if (east + 0.8f <= h.max.x)
                {
                    AddCrosswalk(east, centerZ, y, h.size.z, false);
                    count++;
                }

                if (west - 0.8f >= h.min.x)
                {
                    AddCrosswalk(west, centerZ, y, h.size.z, false);
                    count++;
                }
            }
        }

        if (vertices.Count == 0)
        {
            Debug.LogWarning("No suitable intersections found.");
            return;
        }

        GameObject old =
            GameObject.Find("Generated Crosswalks");

        if (old != null)
            Undo.DestroyObjectImmediate(old);

        GameObject parent =
            new GameObject("Generated Crosswalks");

        Undo.RegisterCreatedObjectUndo(parent, "Generate Crosswalks");

        string meshPath =
            "Assets/Materials/CrosswalkMesh.asset";

        Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);

        if (mesh == null)
        {
            mesh = new Mesh();
            AssetDatabase.CreateAsset(mesh, meshPath);
        }

        Undo.RecordObject(mesh, "Update Crosswalk Mesh");

        mesh.Clear();
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        parent.AddComponent<MeshFilter>().sharedMesh = mesh;

        MeshRenderer rendererComponent =
            parent.AddComponent<MeshRenderer>();

        string materialPath =
            "Assets/Materials/CrosswalkMaterial.mat";

        Material material =
            AssetDatabase.LoadAssetAtPath<Material>(materialPath);

        if (material == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");

            if (shader == null)
                shader = Shader.Find("Standard");

            material = new Material(shader);
            material.color = new Color32(240, 240, 235, 255);

            AssetDatabase.CreateAsset(material, materialPath);
        }

        rendererComponent.sharedMaterial = material;

        rendererComponent.shadowCastingMode =
            UnityEngine.Rendering.ShadowCastingMode.Off;

        EditorUtility.SetDirty(mesh);
        AssetDatabase.SaveAssets();

        Selection.activeGameObject = parent;

        Debug.Log("Created " + count + " crosswalks!");
    }

    private static void AddCrosswalk(
        float x, float z, float y,
        float roadWidth, bool verticalRoad)
    {
        float usableWidth = roadWidth - 1f;

        if (usableWidth <= 0)
            return;

        int stripes = Mathf.Clamp(
            Mathf.FloorToInt(usableWidth / 1.05f), 3, 10);

        float spacing = usableWidth / stripes;
        float stripeWidth = spacing * 0.55f;

        for (int i = 0; i < stripes; i++)
        {
            float offset = -usableWidth / 2f
                         + spacing * (i + 0.5f);

            if (verticalRoad)
            {
                AddRectangle(
                    x + offset, z, y,
                    stripeWidth, 1.6f);
            }
            else
            {
                AddRectangle(
                    x, z + offset, y,
                    1.6f, stripeWidth);
            }
        }
    }

    private static void AddRectangle(
        float x, float z, float y,
        float width, float length)
    {
        int index = vertices.Count;

        vertices.Add(new Vector3(
            x - width / 2f, y, z - length / 2f));

        vertices.Add(new Vector3(
            x - width / 2f, y, z + length / 2f));

        vertices.Add(new Vector3(
            x + width / 2f, y, z + length / 2f));

        vertices.Add(new Vector3(
            x + width / 2f, y, z - length / 2f));

        triangles.Add(index);
        triangles.Add(index + 1);
        triangles.Add(index + 2);

        triangles.Add(index);
        triangles.Add(index + 2);
        triangles.Add(index + 3);
    }
}