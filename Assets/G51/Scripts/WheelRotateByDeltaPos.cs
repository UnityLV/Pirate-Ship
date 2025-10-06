using System;
using UnityEngine;
[ExecuteAlways]
public class WheelRotateByDeltaPos : MonoBehaviour
{
    float distance;
    private Vector3 lastPos;
    private Vector3 currentPos;
    public Renderer myRenderer;
    public Renderer myRenderer2;
    private MaterialPropertyBlock block;

    private void OnEnable()
    {
        block = new MaterialPropertyBlock();
        distance = 0;
    }

    private void LateUpdate()
    {
        currentPos = transform.position;
        distance += Vector3.Distance(lastPos, currentPos);
        lastPos = currentPos;

        if (myRenderer)
        {
            if (myRenderer.HasPropertyBlock())
            {
                myRenderer.GetPropertyBlock(block);
            }
        
            block.SetFloat("_Distance", distance);
            myRenderer.SetPropertyBlock(block);
        }

        if (myRenderer2)
        {
            myRenderer2.SetPropertyBlock(block);
        }
    }
}
