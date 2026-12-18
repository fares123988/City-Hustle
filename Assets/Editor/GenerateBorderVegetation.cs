using UnityEngine;
using UnityEditor;

public class GenerateBorderVegetation
{
    private static System.Random random;

    private static Material trunkMaterial;
    private static Material leavesMaterial;
    private static Material darkLeavesMaterial;
    private static Material hillMaterial;

    [MenuItem("Tools/City Hustle/Generate Border Vegetation")]
    public static void Generate()
    {
        GameObject roads = GameObject.Find("Roads");
        GameObject ground = GameObject.Find("Ground");

        if (roads == null || ground == null)
        {
            Debug.LogError("Roads or Ground not found.");
            return;
        }

        Renderer groundRenderer =
            ground.GetComponent<Renderer>();

        if (groundRenderer == null)
            return;

        Renderer[] roadRenderers =
            roads.GetComponentsInChildren<Renderer>();

        if (roadRenderers.Length == 0)
            return;

        Bounds cityBounds = roadRenderers[0].bounds;

        foreach (Renderer renderer in roadRenderers)
            cityBounds.Encapsulate(renderer.bounds);

        Bounds groundBounds = groundRenderer.bounds;

        GameObject old =
            GameObject.Find("Generated Border Vegetation");

        if (old != null)
            Undo.DestroyObjectImmediate(old);

        GameObject parent =
            new GameObject("Generated Border Vegetation");

        Undo.RegisterCreatedObjectUndo(
            parent, "Generate Border Vegetation");

        random = new System.Random(42);

        // Create materials
        trunkMaterial =
            MakeMaterial("BorderTreeTrunk", "#715037");

        leavesMaterial =
            MakeMaterial("BorderTreeLeaves", "#347D36");

        darkLeavesMaterial =
            MakeMaterial("BorderTreeDarkLeaves", "#235C2C");

        hillMaterial =
            MakeMaterial("BorderHillGreen", "#419F38");

        float groundY = groundBounds.max.y;

        int count = 0;

        // Two rows of mixed vegetation
        for (int row = 0; row < 2; row++)
        {
            float offset = 7f + row * 12f;
            float spacing = row == 0 ? 10f : 13f;

            // North and south borders
            for (float x = cityBounds.min.x - offset;
                x <= cityBounds.max.x + offset;
                x += spacing)
            {
                count += TryDecoration(
                    parent.transform,
                    x + Range(-1.5f, 1.5f),
                    cityBounds.max.z + offset,
                    groundY,
                    groundBounds);

                count += TryDecoration(
                    parent.transform,
                    x + Range(-1.5f, 1.5f),
                    cityBounds.min.z - offset,
                    groundY,
                    groundBounds);
            }

            // East and west borders
            for (float z = cityBounds.min.z;
                z <= cityBounds.max.z;
                z += spacing)
            {
                count += TryDecoration(
                    parent.transform,
                    cityBounds.max.x + offset,
                    z + Range(-1.5f, 1.5f),
                    groundY,
                    groundBounds);

                count += TryDecoration(
                    parent.transform,
                    cityBounds.min.x - offset,
                    z + Range(-1.5f, 1.5f),
                    groundY,
                    groundBounds);
            }
        }

        AssetDatabase.SaveAssets();

        Selection.activeGameObject = parent;

        Debug.Log("Created " + count + " border decorations!");
    }

    private static int TryDecoration(
        Transform parent,
        float x, float z, float y,
        Bounds ground)
    {
        if (x < ground.min.x + 6f ||
            x > ground.max.x - 6f ||
            z < ground.min.z + 6f ||
            z > ground.max.z - 6f)
            return 0;

        Vector3 position = new Vector3(x, y, z);

        // Keep the starting area and warehouse clear
        if (NearObject(position, "Player", 12f) ||
            NearObject(position, "Police", 12f) ||
            NearObject(position, "Green Marker", 22f) ||
            NearObject(position, "WarehouseRoof", 22f))
            return 0;

        // Randomly select the decoration type
        double choice = random.NextDouble();

        if (choice < 0.25)
        {
            CreateTree(parent, position);
        }
        else if (choice < 0.65)
        {
            CreateBush(parent, position);
        }
        else
        {
            CreateHill(parent, position);
        }

        return 1;
    }

    private static void CreateTree(
        Transform parent,
        Vector3 position)
    {
        GameObject tree = new GameObject("Border Tree");

        tree.transform.SetParent(parent);
        tree.transform.position = position;

        Undo.RegisterCreatedObjectUndo(
            tree, "Border Tree");

        float height = Range(3f, 5f);
        float crownSize = Range(3.2f, 5f);

        // Tree trunk
        GameObject trunk =
            GameObject.CreatePrimitive(
                PrimitiveType.Cylinder);

        trunk.name = "Tree Trunk";

        trunk.transform.SetParent(
            tree.transform, false);

        trunk.transform.localPosition =
            new Vector3(0, height / 2f, 0);

        trunk.transform.localScale =
            new Vector3(
                0.5f,
                height / 2f,
                0.5f);

        trunk.GetComponent<Renderer>().sharedMaterial =
            trunkMaterial;

        // Keep trunk collision
        Undo.RegisterCreatedObjectUndo(
            trunk, "Tree Trunk");

        // Tree leaves
        GameObject leaves =
            GameObject.CreatePrimitive(
                PrimitiveType.Sphere);

        leaves.name = "Tree Leaves";

        leaves.transform.SetParent(
            tree.transform, false);

        leaves.transform.localPosition =
            new Vector3(0, height + 0.5f, 0);

        leaves.transform.localScale =
            new Vector3(
                crownSize,
                crownSize * 0.85f,
                crownSize);

        leaves.GetComponent<Renderer>().sharedMaterial =
            random.NextDouble() > 0.5
            ? leavesMaterial
            : darkLeavesMaterial;

        Object.DestroyImmediate(
            leaves.GetComponent<Collider>());

        Undo.RegisterCreatedObjectUndo(
            leaves, "Tree Leaves");
    }

    private static void CreateBush(
        Transform parent,
        Vector3 position)
    {
        GameObject bush =
            new GameObject("Border Bush");

        bush.transform.SetParent(parent);
        bush.transform.position = position;

        Undo.RegisterCreatedObjectUndo(
            bush, "Border Bush");

        // Three combined spheres create a bush
        for (int i = 0; i < 3; i++)
        {
            float size = Range(1.4f, 2.5f);

            GameObject leaves =
                GameObject.CreatePrimitive(
                    PrimitiveType.Sphere);

            leaves.name = "Bush Leaves";

            leaves.transform.SetParent(
                bush.transform, false);

            leaves.transform.localPosition =
                new Vector3(
                    Range(-0.9f, 0.9f),
                    size * 0.3f,
                    Range(-0.6f, 0.6f));

            leaves.transform.localScale =
                new Vector3(
                    size,
                    size * 0.7f,
                    size);

            leaves.GetComponent<Renderer>().sharedMaterial =
                random.NextDouble() > 0.5
                ? leavesMaterial
                : darkLeavesMaterial;

            Object.DestroyImmediate(
                leaves.GetComponent<Collider>());

            Undo.RegisterCreatedObjectUndo(
                leaves, "Bush Leaves");
        }
    }

    private static void CreateHill(
        Transform parent,
        Vector3 position)
    {
        GameObject hill =
            GameObject.CreatePrimitive(
                PrimitiveType.Sphere);

        hill.name = "Border Hill";

        hill.transform.SetParent(parent);

        hill.transform.position =
            position + new Vector3(0, -0.2f, 0);

        hill.transform.localScale =
            new Vector3(
                Range(6f, 10f),
                Range(2.5f, 4f),
                Range(6f, 10f));

        hill.transform.rotation =
            Quaternion.Euler(
                0, Range(0, 360), 0);

        hill.GetComponent<Renderer>().sharedMaterial =
            hillMaterial;

        // Hills are decorative, not driveable terrain
        Object.DestroyImmediate(
            hill.GetComponent<Collider>());

        Undo.RegisterCreatedObjectUndo(
            hill, "Border Hill");
    }

    private static bool NearObject(
        Vector3 position,
        string objectName,
        float distance)
    {
        GameObject obj = GameObject.Find(objectName);

        if (obj == null)
            return false;

        Vector3 difference =
            position - obj.transform.position;

        difference.y = 0;

        return difference.magnitude < distance;
    }

    private static float Range(float min, float max)
    {
        return min +
            (float)random.NextDouble() * (max - min);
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