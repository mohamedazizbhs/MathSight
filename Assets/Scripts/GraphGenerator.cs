using System;
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class GraphGenerator : MonoBehaviour
{
    [Header("Résolution / Domaine")]
    [Range(5, 80)]
    public int size = 25;

    [Range(0.01f, 2f)]
    public float a = 1f;

    public enum FunctionType { Paraboloid, Saddle, Wave, Custom }
    public FunctionType currentFunction = FunctionType.Paraboloid;

    [Header("Présentation AR (mètres)")]
    public float targetWidthMeters = 0.30f;
    public float targetHeightMeters = 0.10f;
    public bool clampToGround = true;

    [Header("Option A (hauteur constante, forme visible)")]
    [Range(1f, 12f)]
    public float gain = 6f;

    [Header("Custom Builder")]
    public CustomFunctionProvider customProvider;

    private Mesh mesh;
    private MeshFilter meshFilter;
    private MeshRenderer meshRenderer;

    void Awake()
    {
        meshFilter = GetComponent<MeshFilter>();
        meshRenderer = GetComponent<MeshRenderer>();

        if (customProvider == null)
            customProvider = GetComponent<CustomFunctionProvider>();

        Material mat = new Material(Shader.Find("Sprites/Default"));
        meshRenderer.material = mat;

        GenerateGraph();
    }

    public void GenerateGraph()
    {
        mesh = new Mesh { name = "GraphMesh" };

        int count = (2 * size + 1);
        int vertCount = count * count;

        Vector3[] vertices = new Vector3[vertCount];
        Color[] colors = new Color[vertCount];

        float halfH = targetHeightMeters * 0.5f;

        // vertices
        for (int xi = 0; xi < count; xi++)
        {
            for (int zi = 0; zi < count; zi++)
            {
                int x = xi - size;
                int z = zi - size;

                float nx = (float)x / (2f * size); // -0.5..0.5
                float nz = (float)z / (2f * size); // -0.5..0.5

                float raw = ComputeRaw(nx, nz);               // dépend de a / custom
                float y = (float)Math.Tanh(raw * gain) * halfH;

                int idx = xi * count + zi;
                vertices[idx] = new Vector3(nx, y, nz);
            }
        }

        // clamp to ground
        if (clampToGround)
        {
            float minY = float.PositiveInfinity;
            for (int i = 0; i < vertices.Length; i++)
                minY = Mathf.Min(minY, vertices[i].y);

            for (int i = 0; i < vertices.Length; i++)
                vertices[i].y -= minY;
        }

        // colors
        float cMin = float.PositiveInfinity;
        float cMax = float.NegativeInfinity;
        for (int i = 0; i < vertices.Length; i++)
        {
            cMin = Mathf.Min(cMin, vertices[i].y);
            cMax = Mathf.Max(cMax, vertices[i].y);
        }

        for (int i = 0; i < vertices.Length; i++)
        {
            float t = Mathf.InverseLerp(cMin, cMax, vertices[i].y);
            colors[i] = Color.Lerp(Color.cyan, Color.red, t);
        }

        // triangles (double face)
        int faceCount = (count - 1) * (count - 1);
        int[] triangles = new int[faceCount * 12];
        int triIdx = 0;

        for (int xi = 0; xi < count - 1; xi++)
        {
            for (int zi = 0; zi < count - 1; zi++)
            {
                int a0 = xi * count + zi;
                int a1 = xi * count + zi + 1;
                int b0 = (xi + 1) * count + zi;
                int b1 = (xi + 1) * count + zi + 1;

                triangles[triIdx++] = a0; triangles[triIdx++] = b0; triangles[triIdx++] = a1;
                triangles[triIdx++] = a1; triangles[triIdx++] = b0; triangles[triIdx++] = b1;

                triangles[triIdx++] = a0; triangles[triIdx++] = a1; triangles[triIdx++] = b0;
                triangles[triIdx++] = a1; triangles[triIdx++] = b1; triangles[triIdx++] = b0;
            }
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.colors = colors;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        meshFilter.mesh = mesh;

        transform.localScale = Vector3.one * targetWidthMeters;
    }

    float ComputeRaw(float nx, float nz)
    {
        switch (currentFunction)
        {
            case FunctionType.Paraboloid:
                return a * (nx * nx + nz * nz);

            case FunctionType.Saddle:
                return a * (nx * nx - nz * nz);

            case FunctionType.Wave:
                // a = fréquence (visible même avec hauteur constante)
                float freq = Mathf.Lerp(1f, 6f, Mathf.InverseLerp(0.1f, 2f, a));
                return Mathf.Sin(freq * nx * Mathf.PI * 2f) * Mathf.Cos(freq * nz * Mathf.PI * 2f);

            case FunctionType.Custom:
                // IMPORTANT: ici a agit comme "intensité" globale du builder
                if (customProvider == null) return 0f;
                return a * customProvider.ComputeRaw(nx, nz);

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