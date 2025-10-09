using Unity.VisualScripting;
using UnityEngine;

public static class MonoBehaviourExtensions
{

    public static T GetOrAddComponent<T>(this MonoBehaviour mono) where T : Component
    {
        if (mono.TryGetComponent(out T component))
        {
            return component;
        }

        return mono.AddComponent<T>();
    }
    
    public static string GetChildPath(this MonoBehaviour parent, Component child)
    {
        Transform parentTransform = parent.transform;
        Transform childTransform = child.transform;
        
        // Проверка, что child действительно потомок parent
        if (!childTransform.IsChildOf(parentTransform))
            return null;
        
        string path = childTransform.name;
        Transform current = childTransform;
        
        while (current.parent != null && current.parent != parentTransform)
        {
            current = current.parent;
            path = current.name + "/" + path;
        }
        
        return path;
    }
}