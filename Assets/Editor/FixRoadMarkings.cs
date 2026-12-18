using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class FixRoadMarkings
{
    [MenuItem("Tools/City Hustle/Fix Road Markings")]
    public static void Fix()
    {
        GameObject markings =
            GameObject.Find("Street Markings");

        GameObject crosswalks =
            GameObject.Find("Generated Crosswalks");

        if (markings == null || crosswalks == null)
        {
            Debug.LogError(
                "Road markings or crosswalks not found.");
            return;
        }

        MeshFilter filter =
            crosswalks.GetComponent<MeshFilter>();

        if (filter == null || filter.sharedMesh == null)
        {
            Debug.LogError("Crosswalk mesh not found.");
            return;
        }

        Vector3[] vertices = filter.sharedMesh.vertices;

        List<Bounds> crossingAreas = new List<Bounds>();

        // Detect each white crosswalk stripe.
        for (int i = 0; i + 3 < vertices.Length; i += 4)
        {
            Bounds area = new Bounds(
                crosswalks.transform.TransformPoint(vertices[i]),
                Vector3.zero);

            for (int j = 1; j < 4; j++)
            {
                area.Encapsulate(
                    crosswalks.transform.TransformPoint(
                        vertices[i + j]));
            }

            // Include the gaps between white stripes.
            area.Expand(new Vector3(0.8f, 0f, 0.8f));

            crossingAreas.Add(area);
        }

        Renderer[] roadLines =
            markings.GetComponentsInChildren<Renderer>();

        int fixedCount = 0;

        foreach (Renderer line in roadLines)
        {
            Bounds lineBounds = line.bounds;

            // Avoid disabling large combined road objects.
            if (Mathf.Max(
                lineBounds.size.x,
                lineBounds.size.z) > 25f)
                continue;

            foreach (Bounds crossing in crossingAreas)
            {
                bool overlap =
                    lineBounds.max.x >= crossing.min.x &&
                    lineBounds.min.x <= crossing.max.x &&
                    lineBounds.max.z >= crossing.min.z &&
                    lineBounds.min.z <= crossing.max.z;

                if (overlap)
                {
                    Undo.RecordObject(
                        line.gameObject, "Fix Road Marking");

                    line.gameObject.SetActive(false);

                    fixedCount++;
                    break;
                }
            }
        }

        Debug.Log("Fixed " + fixedCount +
                  " overlapping road markings!");
    }
}