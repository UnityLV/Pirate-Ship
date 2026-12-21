using UnityEngine;
/// <summary>
/// accumulates world distance moved and pushes it to shader property _Distance via PropertyBlock
/// </summary>
[ExecuteAlways]
public class WheelRotateByDeltaPos : MonoBehaviour
{
    private static readonly int DistancePropertyId = Shader.PropertyToID("_Distance");
    private float distance;
    private Vector3 lastPos;
    private Vector3 currentPos;
    public Renderer myRenderer;
    public Renderer myRenderer2;
    private MaterialPropertyBlock block;

    private void OnEnable()
    {
        block ??= new MaterialPropertyBlock();
        lastPos = transform.position;
        distance = 0;
    }

    private void LateUpdate()
    {
        currentPos = transform.position;
        distance += Vector3.Distance(lastPos, currentPos);
        lastPos = currentPos;

        if (myRenderer != null)
        {
            block.Clear();
            myRenderer.GetPropertyBlock(block);
            block.SetFloat(DistancePropertyId, distance);
            myRenderer.SetPropertyBlock(block);
        }

        if (myRenderer2 != null)
        {
            block.Clear();
            myRenderer2.GetPropertyBlock(block);
            block.SetFloat(DistancePropertyId, distance);
            myRenderer2.SetPropertyBlock(block);
        }
    }
}
