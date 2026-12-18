
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;

public class GenerateRoadLines
{
    [MenuItem("Tools/City Hustle/Generate Road Lines")]
    public static void Generate()
    {
        GameObject roads = GameObject.Find("Roads");

        if (roads == null)
        {
            Debug.LogError("Roads group not found.");
            return;
        }

        GameObject old = GameObject.Find("Street Markings");
        Material material = null;

        if (old != null)
        {
            Renderer sample = old.GetComponentInChildren<Renderer>();

            if (sample != null)
                material = sample.sharedMaterial;
        }

        if (material == null)
        {
            foreach (Renderer r in
                Object.FindObjectsOfType<Renderer>(true))
            {
                if (r.gameObject.name == "RoadLine")
                {
                    material = r.sharedMaterial;
                    break;
                }
            }
        }

        if (material == null)
        {
            Debug.LogError("Road line material not found.");
            return;
        }

        if (old != null)
            Undo.DestroyObjectImmediate(old);

        GameObject group = new GameObject("Street Markings");

        Undo.RegisterCreatedObjectUndo(group, "Road Markings");

        MeshRenderer[] roadMeshes =
            roads.GetComponentsInChildren<MeshRenderer>();

        float dashLength = 2.4f;
        float gap = 1.4f;
        float lineWidth = 0.28f;

        int count = 0;

        foreach (MeshRenderer road in roadMeshes)
        {
            Bounds b = road.bounds;

            bool vertical = b.size.z > b.size.x;

            float start = vertical ? b.min.z : b.min.x;
            float end = vertical ? b.max.z : b.max.x;

            List<Vector2> intersections = new List<Vector2>();

            foreach (MeshRenderer other in roadMeshes)
            {
                if (other == road)
                    continue;

                Bounds ob = other.bounds;
                bool otherVertical = ob.size.z > ob.size.x;

                if (vertical == otherVertical)
                    continue;

                bool crosses = vertical ?
                    b.center.x >= ob.min.x &&
                    b.center.x <= ob.max.x :
                    b.center.z >= ob.min.z &&
                    b.center.z <= ob.max.z;

                if (!crosses)
                    continue;

                float from = vertical ? ob.min.z : ob.min.x;
                float to = vertical ? ob.max.z : ob.max.x;

                if (to > start && from < end)
                {
                    intersections.Add(new Vector2(
                        Mathf.Clamp(from, start, end),
                        Mathf.Clamp(to, start, end)));
                }
            }

            intersections.Sort((a, c) => a.x.CompareTo(c.x));

            float current = start;

            foreach (Vector2 intersection in intersections)
            {
                AddSegment(current, intersection.x,
                    b, vertical, group, material,
                    dashLength, gap, lineWidth, ref count);

                current = Mathf.Max(current, intersection.y);
            }

            AddSegment(current, end,
                b, vertical, group, material,
                dashLength, gap, lineWidth, ref count);
        }

        EditorSceneManager.MarkSceneDirty(group.scene);

        Debug.Log("Created " + count + " road markings!");
    }

    static void AddSegment(
        float start, float end,
        Bounds b, bool vertical,
        GameObject group, Material material,
        float dashLength, float gap,
        float lineWidth, ref int count)
    {
        start += 0.3f;
        end -= 0.3f;

        float length = end - start;

        if (length < dashLength)
            return;

        int amount = Mathf.FloorToInt(
            (length + gap) / (dashLength + gap));

        if (amount < 1)
            return;

        float actualGap =
            (length - amount * dashLength) / (amount + 1);

        for (int i = 0; i < amount; i++)
        {
            float point = start + actualGap +
                dashLength / 2f +
                i * (dashLength + actualGap);

            Vector3 position = b.center;
            position.y = b.max.y + 0.02f;

            if (vertical)
                position.z = point;
            else
                position.x = point;

            GameObject line =
                GameObject.CreatePrimitive(PrimitiveType.Cube);

            line.name = "Dash " + count;

            line.transform.SetParent(group.transform);
            line.transform.position = position;

            line.transform.localScale = vertical ?
                new Vector3(lineWidth, 0.02f, dashLength) :
                new Vector3(dashLength, 0.02f, lineWidth);

            line.GetComponent<Renderer>().sharedMaterial =
                material;

            Object.DestroyImmediate(
                line.GetComponent<BoxCollider>());

            Undo.RegisterCreatedObjectUndo(line, "Road Dash");

            count++;
        }
    }
}
