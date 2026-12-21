using System.Collections.Generic;
using System.Linq;
using NaughtyAttributes;
using UnityEngine;

/// <summary>
/// caches a module's original SpriteRenderer colors so temporary tinting can be reverted
/// </summary>
#pragma warning disable CS8601
public class ItemView : MonoBehaviour
{
    public List<Color> originalColors;

    private void OnValidate()
    {
        RememberOriginalColors();
    }

    [Button]
    public void RememberOriginalColors()
    {
        originalColors = new();
        foreach (SpriteRenderer sprite in GetComponentsInChildren<SpriteRenderer>())
        {
            originalColors.Add(sprite.color);
        }
    }

    [Button]
    public void SetOriginalColors()
    {
        
        foreach (var (spriteRenderer, color) in GetComponentsInChildren<SpriteRenderer>().Zip(originalColors,((spriteRenderer, color) => (spriteRenderer, color))))
        {
            spriteRenderer.color = color;
        }
    }

    public void SetColor(Color color)
    {
        if (color == Color.white)
        {
            return;
        }
        
        foreach (SpriteRenderer sprite in GetComponentsInChildren<SpriteRenderer>())
        {
            sprite.color = (sprite.color + color + color) / 3;
        }
    }
}