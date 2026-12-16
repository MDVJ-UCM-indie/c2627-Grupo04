using UnityEngine;
using UnityEngine.Rendering;

public class ToroidalRendering : MonoBehaviour
{
    public MeshRenderer meshRenderer;
    public MeshFilter meshFilter;
    private Vector3[] offsets;
    private Matrix4x4[] matrices;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int instance_count = 4;
        offsets = new Vector3[instance_count];
        offsets[0] = new Vector3(0, 0, 8);
        offsets[1] = new Vector3(0, 0, 16);
        offsets[2] = new Vector3(0, 0, -8);
        offsets[3] = new Vector3(0, 0, -16);

        matrices = new Matrix4x4[instance_count];
    }

    // Update is called once per frame
    void Update()
    {
        var rp = new RenderParams(meshRenderer.sharedMaterial)
        {
            shadowCastingMode = ShadowCastingMode.On,
            receiveShadows = true,
            worldBounds = new Bounds(Vector3.zero, Vector3.one * 1000f) // must enclose all instances
        };

        for (int i = 0; i < offsets.Length; ++i)
        {
            matrices[i] = Matrix4x4.TRS(transform.position + offsets[i], transform.rotation, Vector3.one);
        }

        Graphics.RenderMeshInstanced(rp, meshFilter.sharedMesh, 0, matrices);
    }
}
