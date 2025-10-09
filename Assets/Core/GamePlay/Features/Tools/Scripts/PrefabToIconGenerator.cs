#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.IO;

public class PrefabToIconGenerator : MonoBehaviour
{
    [MenuItem("Tools/Generate Centered Icon From Prefab (Accurate)")]
    public static void GenerateIcon()
    {
        Object prefab = Selection.activeObject;
        if (prefab == null || !(prefab is GameObject))
        {
            EditorUtility.DisplayDialog("Ошибка", "Выберите GameObject префаб в Project окне", "OK");
            return;
        }

        GameObject tempPrefab = PrefabUtility.InstantiatePrefab(prefab) as GameObject;

        // Получаем визуальные bounds всех вложенных renderers
        Bounds bounds = GetBounds(tempPrefab);
        Vector3 boundsCenter = bounds.center;

        // Создаём и настраиваем камеру (смотрит точно в boundsCenter)
        var camGO = new GameObject("PreviewCamera");
        var cam = camGO.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.Color;
        cam.backgroundColor = new Color(0,0,0,0); // Прозрачный фон
        cam.orthographic = true;
        cam.cullingMask = LayerMask.GetMask("Default");
        cam.allowHDR = false;
        cam.allowMSAA = false;

        // Камеру ставим на нужную дистанцию по Z и смотрим в центр bounds
        float camDist = 10f; // Можно больше для крупных моделей
        camGO.transform.position = boundsCenter + Vector3.back * camDist;
        camGO.transform.LookAt(boundsCenter);

        // Орто-камера: size с учетом экстентов по Y/В, с небольшим запасом
        float padding = 1.1f;
        cam.orthographicSize = Mathf.Max(bounds.extents.y, bounds.extents.x) * padding;

        // Выравнивание aspect ratio если объект сильно вытянут по X
        int textureSize = 256;
        float aspect = (float)textureSize / textureSize;
        float modelAspect = bounds.size.x / bounds.size.y;
        if (modelAspect > 1f)
        {
            cam.orthographicSize *= modelAspect / aspect;
        }

        var rt = new RenderTexture(textureSize, textureSize, 24, RenderTextureFormat.ARGB32);
        cam.targetTexture = rt;
        RenderTexture.active = rt;
        cam.Render();

        Texture2D tex = new Texture2D(textureSize, textureSize, TextureFormat.ARGB32, false, true);
        tex.ReadPixels(new Rect(0, 0, textureSize, textureSize), 0, 0);
        tex.Apply();

        string dir = "Assets/G51/UICopy";
        if (!Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        string savePath = Path.Combine(dir, prefab.name + "_icon.png");
        File.WriteAllBytes(savePath, tex.EncodeToPNG());
        Debug.Log("Сохранено: " + savePath);

        RenderTexture.active = null;
        cam.targetTexture = null;
        DestroyImmediate(rt);
        DestroyImmediate(tex);
        DestroyImmediate(camGO);
        DestroyImmediate(tempPrefab);

        AssetDatabase.Refresh();
        EditorUtility.RevealInFinder(savePath);
    }

    static Bounds GetBounds(GameObject go)
    {
        Renderer[] renderers = go.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0)
            return new Bounds(go.transform.position, Vector3.one);
        Bounds bounds = renderers[0].bounds;
        foreach (var r in renderers)
            bounds.Encapsulate(r.bounds);
        return bounds;
    }
}
#endif
