using Core.GamePlay.Features.Tools.Scripts;
using UnityEngine;

/// <summary>
/// draws a line from player to movement target and feeds length/width to shader via PropertyBlock
/// </summary>
public class PlayerDirectionLine : MonoBehaviour
{
    private static readonly int LineLengthId = Shader.PropertyToID("_LineLength");
    private static readonly int LineWidthId = Shader.PropertyToID("_LineWidth");

    public LineRenderer line;
    public Transform endOfLine;
    [Min(0.05f)] public float lineWidth = 0.5f;

    private MaterialPropertyBlock propertyBlock;

    private void Awake()
    {
        EnsureSetup();
    }

    private void EnsureSetup()
    {
        if (propertyBlock == null)
        {
            propertyBlock = new MaterialPropertyBlock();
        }

        if (line != null)
        {
            line.textureMode = LineTextureMode.Stretch;
            line.widthMultiplier = lineWidth;
            line.useWorldSpace = true;
            if (line.positionCount != 2)
            {
                line.positionCount = 2;
            }
        }
    }

    private void Update()
    {
        if (player == null || line == null)
        {
            return;
        }

        bool isVisible = moveSystem.enabled && moveSystem.Input != Vector2.zero;

        if (endOfLine != null)
        {
            if (isVisible)
            {
                endOfLine.Enable();
            }
            else
            {
                endOfLine.Disable();
            }
        }

        if (!isVisible)
        {
            line.enabled = false;
            return;
        }

        EnsureSetup();

        Vector2 from = player.transform.position;
        Vector2 to = moveSystem.DestanationPosition;
        float length = Vector2.Distance(from, to);

        line.enabled = length > 0.001f;
        line.widthMultiplier = lineWidth;
        line.SetPosition(0, from);
        line.SetPosition(1, to);

        line.GetPropertyBlock(propertyBlock);
        propertyBlock.SetFloat(LineLengthId, length);
        propertyBlock.SetFloat(LineWidthId, lineWidth);
        line.SetPropertyBlock(propertyBlock);

        if (endOfLine != null)
        {
            endOfLine.position = to;
        }
    }
}