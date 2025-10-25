using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class BossSpawner : MonoBehaviour
{
    public Vector3 bossSpawnPoint;
    public int LastSpawnedBossId;

    public Boss[] bosses;

    public int nextBossIndex;

    public Boss Spawn()
    {
        if (nextBossIndex == bosses.Length) nextBossIndex = 0;
        LastSpawnedBossId = nextBossIndex++;
        return Instantiate(bosses[LastSpawnedBossId], bossSpawnPoint, Quaternion.identity);
    }



    private void OnDrawGizmos()
    {
        DrawTextAtWorldPosition(bossSpawnPoint,"BOSS",Color.red);
    }
    
    public static void DrawTextAtWorldPosition(Vector3 worldPosition, string text, Color color = default, int fontSize = 12, Vector3 offset = default)
    {
        if (color == default) color = Color.white;
        
        // Создаём стиль с нужным цветом и размером шрифта
        GUIStyle style = new GUIStyle(GUI.skin.label)
        {
            fontSize = fontSize,
            normal = new GUIStyleState { textColor = color },
            alignment = TextAnchor.MiddleCenter
        };

        // Применяем смещение к позиции (удобно для размещения над объектом)
        Vector3 finalPosition = worldPosition + offset;

        // Рисуем текст в 3D пространстве
        UnityEditor.Handles.Label(finalPosition, text, style);
    }
}