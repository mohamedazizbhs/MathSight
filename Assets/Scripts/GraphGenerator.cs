using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class GraphGenerator : MonoBehaviour
{
    [Header("Résolution")]
    [Range(5, 100)]
    public int size = 60;

    [Header("Paramètre mathématique")]
    [Range(0.1f, 5f)]
    public float a = 1f;

    public enum FunctionType
    {
        Paraboloid,
        Saddle,
        Wave,
        Custom
    }

    [Header("Fonction actuelle")]
    public FunctionType currentFunction = FunctionType.Paraboloid;

    [Header("Dimensions du graphe")]
    [Tooltip("Largeur totale sur X")]
    public float graphWidth = 0.40f;

    [Tooltip("Profondeur totale sur Z")]
    public float graphDepth = 0.40f;

    [Tooltip("Échelle verticale générale")]
    public float verticalScale = 0.08f;

    [Tooltip("Si activé, le graphe repose sur le sol (minY = 0)")]
    public bool clampToGround = true;

    [Header("Onde")]
    public float waveFrequency = 2f;

    [Header("Mode personnalisé")]
    public CustomFunctionProvider customProvider;

    [Header("Matériau")]
    public Material graphMaterial;

    private Mesh mesh;
    private MeshFilter meshFilter;
    private MeshRenderer meshRenderer;

    void Awake()
    {
        meshFilter = GetComponent<MeshFilter>();
        meshRenderer = GetComponent<MeshRenderer>();

        // Crée UN SEUL mesh
        mesh = new Mesh();
        mesh.name = "GraphMesh";
        meshFilter.mesh = mesh;

        // Matériau
        if (graphMaterial != null)
        {
            meshRenderer.material = graphMaterial;
        }

        GenerateGraph();
    }

    public void GenerateGraph()
    {
        if (meshFilter == null)
            meshFilter = GetComponent<MeshFilter>();

        if (meshRenderer == null)
            meshRenderer = GetComponent<MeshRenderer>();

        if (mesh == null)
        {
            mesh = new Mesh();
            mesh.name = "GraphMesh";
            meshFilter.mesh = mesh;
        }

        mesh.Clear();

        int count = size + 1;

        Vector3[] vertices = new Vector3[count * count];
        Color[] colors = new Color[count * count];
        Vector2[] uvs = new Vector2[count * count];

        float minY = float.PositiveInfinity;
        float maxY = float.NegativeInfinity;

        float halfWidth = graphWidth * 0.5f;
        float halfDepth = graphDepth * 0.5f;

        // Génération des sommets
        for (int x = 0; x < count; x++)
        {
            for (int z = 0; z < count; z++)
            {
                // normalisé entre -1 et 1
                float nx = Mathf.Lerp(-1f, 1f, (float)x / size);
                float nz = Mathf.Lerp(-1f, 1f, (float)z / size);

                float rawY = ComputeRaw(nx, nz);
                float y = rawY * verticalScale;

                int index = x * count + z;

                vertices[index] = new Vector3(nx * halfWidth, y, nz * halfDepth);
                uvs[index] = new Vector2((float)x / size, (float)z / size);

                if (y < minY) minY = y;
                if (y > maxY) maxY = y;
            }
        }

        // Pose le graphe sur le plan
        if (clampToGround)
        {
            for (int i = 0; i < vertices.Length; i++)
            {
                vertices[i].y -= minY;
            }

            maxY -= minY;
            minY = 0f;
        }

        // Couleurs selon hauteur
        for (int i = 0; i < vertices.Length; i++)
        {
            float t = Mathf.InverseLerp(minY, maxY, vertices[i].y);
            colors[i] = Color.Lerp(Color.cyan, Color.red, t);
        }

        // Triangles (UNE seule face)
        int[] triangles = new int[size * size * 6];
        int triIndex = 0;

        for (int x = 0; x < size; x++)
        {
            for (int z = 0; z < size; z++)
            {
                int i0 = x * count + z;
                int i1 = i0 + 1;
                int i2 = (x + 1) * count + z;
                int i3 = i2 + 1;

                triangles[triIndex++] = i0;
                triangles[triIndex++] = i2;
                triangles[triIndex++] = i1;

                triangles[triIndex++] = i1;
                triangles[triIndex++] = i2;
                triangles[triIndex++] = i3;
            }
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.colors = colors;
        mesh.uv = uvs;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        Debug.Log($"✅ Graphe généré : {currentFunction}, a = {a}");
    }

    float ComputeRaw(float x, float z)
    {
        switch (currentFunction)
        {
            case FunctionType.Paraboloid:
                // Comme ton image : z = a(x² + y²)
                return a * 0.4f * (x * x + z * z);

            case FunctionType.Saddle:
                return a * 0.4f * (x * x - z * z);

            case FunctionType.Wave:
                // ici a agit sur l’amplitude
                return a * Mathf.Sin(waveFrequency * x) * Mathf.Cos(waveFrequency * z);

            case FunctionType.Custom:
                if (customProvider != null)
                    return a * customProvider.ComputeRaw(x, z);
                return 0f;

            default:
                return 0f;
        }
    }

    public void SetParameterA(float value)
    {
        a = value;
        GenerateGraph();
    }

    public void SetFunction(FunctionType type)
    {
        currentFunction = type;
        GenerateGraph();
    }
}