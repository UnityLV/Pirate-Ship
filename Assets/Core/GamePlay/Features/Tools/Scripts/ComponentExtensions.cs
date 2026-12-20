using UnityEngine;

namespace Core.GamePlay.Features.Tools.Scripts;

public static class ComponentExtensions
{
    public static void Disable(this Component c)
    {
        if (c == null)
        {
            return;
        }
        
        c.gameObject.SetActive(false);
    }

    public static void Enable(this Component c)
    {
        if (c == null)
        {
            return;     
        }
        c.gameObject.SetActive(true);
    }
    
    public static void EnableParent(this MonoBehaviour c)
    {
        if (c == null)
        {
            return;     
        }
        
        if (c.transform.parent == null)
        {
            return;     
        }
        c.transform.parent.gameObject.SetActive(true);
    }
    
    public static void DisableParent(this MonoBehaviour c)
    {
        if (c == null)
        {
            return;     
        }
        
        if (c.transform.parent == null)
        {
            return;     
        }
        c.transform.parent.gameObject.SetActive(false);
    }
    

}