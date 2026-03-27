using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class TorusKickExpander : MonoBehaviour
{
    [Header("Torus Shape")]
    public float minMajorRadius = 0.01f;
    public float maxMajorRadius = 10f;
    public float tubeRadius = 0.25f;

    [Header("Resolution")]
    public int radialSegments = 64;
    public int tubeSegments = 24;

    [Header("Input")]
    [Range(0f, 1f)] public float kickValue = 0f;

    [Header("Smoothing")]
    public bool smooth = true;
    public float smoothSpeed = 18f;

    [Header("Visibility")]
    public bool showTorus = true; // 👈 TOGGLE THIS LIVE

    private MeshFilter mf;
    private MeshRenderer mr;
    private Mesh runtimeMesh;

    private Vector3[] vertices;
    private Vector3[] normals;
    private Vector2[] uvs;
    private int[] triangles;

    private float currentMajorRadius;

    public float CurrentRadius => currentMajorRadius;

    void Awake()
    {
        mf = GetComponent<MeshFilter>();
        mr = GetComponent<MeshRenderer>();

        runtimeMesh = new Mesh();
        runtimeMesh.name = "RuntimeTorus";
        runtimeMesh.MarkDynamic();
        mf.sharedMesh = runtimeMesh;

        BuildTopology();

        currentMajorRadius = minMajorRadius;
        UpdateTorus(currentMajorRadius);

        ApplyVisibility();
    }

    void Update()
    {
        float targetRadius = Mathf.Lerp(minMajorRadius, maxMajorRadius, Mathf.Clamp01(kickValue));

        if (smooth)
            currentMajorRadius = Mathf.Lerp(currentMajorRadius, targetRadius, Time.deltaTime * smoothSpeed);
        else
            currentMajorRadius = targetRadius;

        UpdateTorus(currentMajorRadius);

        // 👇 updates live if you toggle in inspector
        ApplyVisibility();
    }

    void ApplyVisibility()
    {
        if (mr != null)
            mr.enabled = showTorus;
    }

    void BuildTopology()
    {
        radialSegments = Mathf.Max(3, radialSegments);
        tubeSegments = Mathf.Max(3, tubeSegments);

        int vertCount = (radialSegments + 1) * (tubeSegments + 1);
        vertices = new Vector3[vertCount];
        normals = new Vector3[vertCount];
        uvs = new Vector2[vertCount];
        triangles = new int[radialSegments * tubeSegments * 6];

        int triIndex = 0;

        for (int ring = 0; ring < radialSegments; ring++)
        {
            for (int side = 0; side < tubeSegments; side++)
            {
                int current = ring * (tubeSegments + 1) + side;
                int nextSide = current + 1;
                int nextRing = (ring + 1) * (tubeSegments + 1) + side;
                int nextRingNextSide = nextRing + 1;

                triangles[triIndex++] = current;
                triangles[triIndex++] = nextRing;
                triangles[triIndex++] = nextSide;

                triangles[triIndex++] = nextSide;
                triangles[triIndex++] = nextRing;
                triangles[triIndex++] = nextRingNextSide;
            }
        }
    }

    void UpdateTorus(float majorRadius)
    {
        int vertIndex = 0;

        for (int ring = 0; ring <= radialSegments; ring++)
        {
            float u = (float)ring / radialSegments;
            float ringAngle = u * Mathf.PI * 2f;

            Vector3 ringCenter = new Vector3(
                Mathf.Cos(ringAngle) * majorRadius,
                0f,
                Mathf.Sin(ringAngle) * majorRadius
            );

            Vector3 outward = new Vector3(
                Mathf.Cos(ringAngle),
                0f,
                Mathf.Sin(ringAngle)
            );

            Vector3 up = Vector3.up;

            for (int side = 0; side <= tubeSegments; side++)
            {
                float v = (float)side / tubeSegments;
                float tubeAngle = v * Mathf.PI * 2f;

                Vector3 normal =
                    outward * Mathf.Cos(tubeAngle) +
                    up * Mathf.Sin(tubeAngle);

                vertices[vertIndex] = ringCenter + normal * tubeRadius;
                normals[vertIndex] = normal.normalized;
                uvs[vertIndex] = new Vector2(u, v);

                vertIndex++;
            }
        }

        runtimeMesh.Clear();
        runtimeMesh.vertices = vertices;
        runtimeMesh.normals = normals;
        runtimeMesh.uv = uvs;
        runtimeMesh.triangles = triangles;
        runtimeMesh.RecalculateBounds();
    }

    public void SetKick(float value)
    {
        kickValue = Mathf.Clamp01(value);
    }
}