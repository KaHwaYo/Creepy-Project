using UnityEngine;

[ExecuteAlways]
[DisallowMultipleComponent]
public sealed class ApartmentBlockBuilder : MonoBehaviour
{
    [SerializeField] private int floors = 5;
    [SerializeField] private int windowColumns = 6;
    [SerializeField] private Vector3 buildingSize = new Vector3(22f, 15f, 10f);
    [SerializeField] private Material wallMaterial;
    [SerializeField] private Material roofMaterial;
    [SerializeField] private Material floorMaterial;

    private const string GeneratedRootName = "Generated Apartment Geometry";
    private static Material windowMaterial;
    private static Material doorMaterial;
    private static Material railMaterial;

    private void OnEnable()
    {
        Build();
    }

    private void Awake()
    {
        Build();
    }

    [ContextMenu("Rebuild Apartment")]
    public void Build()
    {
        floors = Mathf.Max(1, floors);
        windowColumns = Mathf.Max(1, windowColumns);
        buildingSize.x = Mathf.Max(4f, buildingSize.x);
        buildingSize.y = Mathf.Max(3f, buildingSize.y);
        buildingSize.z = Mathf.Max(4f, buildingSize.z);

        ClearGeneratedGeometry();

        Transform root = new GameObject(GeneratedRootName).transform;
        root.SetParent(transform, false);

        float halfWidth = buildingSize.x * 0.5f;
        float halfDepth = buildingSize.z * 0.5f;
        float floorHeight = buildingSize.y / floors;

        CreateCube(root, "Main Concrete Mass", new Vector3(0f, buildingSize.y * 0.5f, 0f), buildingSize, wallMaterial);
        CreateCube(root, "Flat Roof", new Vector3(0f, buildingSize.y + 0.25f, 0f), new Vector3(buildingSize.x + 1.2f, 0.5f, buildingSize.z + 1.2f), roofMaterial);
        CreateCube(root, "Roof Access Room", new Vector3(-halfWidth + 3f, buildingSize.y + 1.35f, -halfDepth + 2.6f), new Vector3(3.2f, 2.2f, 3.2f), wallMaterial);

        CreateCube(root, "Entrance Door", new Vector3(0f, 1.6f, -halfDepth - 0.08f), new Vector3(2.4f, 3.2f, 0.16f), GetDoorMaterial());
        CreateCube(root, "Entrance Canopy", new Vector3(0f, 3.35f, -halfDepth - 0.75f), new Vector3(4f, 0.25f, 1.5f), roofMaterial);
        CreateCube(root, "Front Step", new Vector3(0f, 0.18f, -halfDepth - 1.2f), new Vector3(5f, 0.36f, 2f), floorMaterial);

        BuildWindows(root, halfWidth, halfDepth, floorHeight);
        BuildBalconies(root, halfWidth, halfDepth, floorHeight);
        BuildSideDetails(root, halfWidth, halfDepth);
    }

    private void BuildWindows(Transform root, float halfWidth, float halfDepth, float floorHeight)
    {
        float spacing = buildingSize.x / (windowColumns + 1);

        for (int floor = 0; floor < floors; floor++)
        {
            float y = floorHeight * floor + floorHeight * 0.58f;

            for (int column = 0; column < windowColumns; column++)
            {
                float x = -halfWidth + spacing * (column + 1);
                string suffix = $"F{floor + 1}_C{column + 1}";

                CreateCube(root, "Front Window " + suffix, new Vector3(x, y, -halfDepth - 0.06f), new Vector3(1.45f, 1.05f, 0.12f), GetWindowMaterial());
                CreateCube(root, "Back Window " + suffix, new Vector3(x, y, halfDepth + 0.06f), new Vector3(1.45f, 1.05f, 0.12f), GetWindowMaterial());
            }
        }
    }

    private void BuildBalconies(Transform root, float halfWidth, float halfDepth, float floorHeight)
    {
        for (int floor = 1; floor < floors; floor++)
        {
            float y = floorHeight * floor + 0.3f;

            CreateCube(root, "Balcony Slab " + floor, new Vector3(halfWidth * 0.35f, y, -halfDepth - 0.85f), new Vector3(4.2f, 0.22f, 1.35f), floorMaterial);
            CreateCube(root, "Balcony Rail " + floor, new Vector3(halfWidth * 0.35f, y + 0.75f, -halfDepth - 1.5f), new Vector3(4.2f, 0.25f, 0.15f), GetRailMaterial());
            CreateCube(root, "Balcony Left Rail " + floor, new Vector3(halfWidth * 0.35f - 2.1f, y + 0.55f, -halfDepth - 0.85f), new Vector3(0.15f, 0.8f, 1.2f), GetRailMaterial());
            CreateCube(root, "Balcony Right Rail " + floor, new Vector3(halfWidth * 0.35f + 2.1f, y + 0.55f, -halfDepth - 0.85f), new Vector3(0.15f, 0.8f, 1.2f), GetRailMaterial());
        }
    }

    private void BuildSideDetails(Transform root, float halfWidth, float halfDepth)
    {
        CreateCube(root, "Left Service Shaft", new Vector3(-halfWidth - 0.45f, buildingSize.y * 0.5f, 1.5f), new Vector3(0.9f, buildingSize.y, 2.5f), wallMaterial);
        CreateCube(root, "Right Drain Pipe", new Vector3(halfWidth + 0.12f, buildingSize.y * 0.5f, -halfDepth + 1.2f), new Vector3(0.24f, buildingSize.y, 0.24f), GetRailMaterial());
        CreateCube(root, "Back Utility Door", new Vector3(-halfWidth + 2.2f, 1.35f, halfDepth + 0.08f), new Vector3(1.5f, 2.7f, 0.16f), GetDoorMaterial());
    }

    private GameObject CreateCube(Transform parent, string objectName, Vector3 localPosition, Vector3 localScale, Material material)
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = objectName;
        cube.transform.SetParent(parent, false);
        cube.transform.localPosition = localPosition;
        cube.transform.localRotation = Quaternion.identity;
        cube.transform.localScale = localScale;

        Renderer renderer = cube.GetComponent<Renderer>();
        if (renderer != null && material != null)
        {
            renderer.sharedMaterial = material;
        }

        return cube;
    }

    private void ClearGeneratedGeometry()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);
            if (child.name != GeneratedRootName)
            {
                continue;
            }

            if (Application.isPlaying)
            {
                Destroy(child.gameObject);
            }
            else
            {
                DestroyImmediate(child.gameObject);
            }
        }
    }

    private static Material GetWindowMaterial()
    {
        if (windowMaterial == null)
        {
            windowMaterial = CreateGeneratedMaterial("Generated Apartment Window", new Color(0.03f, 0.05f, 0.07f, 1f));
        }

        return windowMaterial;
    }

    private static Material GetDoorMaterial()
    {
        if (doorMaterial == null)
        {
            doorMaterial = CreateGeneratedMaterial("Generated Apartment Door", new Color(0.09f, 0.055f, 0.035f, 1f));
        }

        return doorMaterial;
    }

    private static Material GetRailMaterial()
    {
        if (railMaterial == null)
        {
            railMaterial = CreateGeneratedMaterial("Generated Apartment Rail", new Color(0.2f, 0.2f, 0.18f, 1f));
        }

        return railMaterial;
    }

    private static Material CreateGeneratedMaterial(string materialName, Color color)
    {
        Shader shader = Shader.Find("Standard");
        if (shader == null)
        {
            shader = Shader.Find("Universal Render Pipeline/Lit");
        }

        if (shader == null)
        {
            return null;
        }

        Material material = new Material(shader);
        material.name = materialName;
        material.hideFlags = HideFlags.HideAndDontSave;
        material.color = color;
        return material;
    }
}
