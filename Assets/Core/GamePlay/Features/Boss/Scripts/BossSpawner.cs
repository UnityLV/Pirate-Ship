using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class BossSpawner : MonoBehaviour
{
    public Vector3 bossSpawnPoint;
    public int LastSpawnedBossId;

    public Boss[] bosses;

    public int nextBossIndex;

    public int SpawnedBossCount { get; private set; }
    public int CurrentLoop { get; private set; } = 1;
    public bool IsFinalBossInLoop => bosses != null && bosses.Length > 0 && LastSpawnedBossId == bosses.Length - 1;

    public Boss Spawn()
    {
        if (bosses == null || bosses.Length == 0)
        {
            Debug.LogError($"{nameof(BossSpawner)}: bosses array is empty.", this);
            return null;
        }

        if (nextBossIndex >= bosses.Length)
        {
            nextBossIndex = 0;
            CurrentLoop++;
        }
        LastSpawnedBossId = nextBossIndex++;
        SpawnedBossCount++;
        return Instantiate(bosses[LastSpawnedBossId], bossSpawnPoint, Quaternion.identity);
    }

#if UNITY_EDITOR
    private static GUIStyle _labelStyle;

    private void OnDrawGizmos()
    {
        DrawTextAtWorldPosition(bossSpawnPoint, "BOSS", Color.red);
    }

    public static void DrawTextAtWorldPosition(Vector3 worldPosition, string text, Color color = default, int fontSize = 12, Vector3 offset = default)
    {
        if (color == default) color = Color.white;

        _labelStyle ??= new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter
        };
        _labelStyle.fontSize = fontSize;
        _labelStyle.normal.textColor = color;

        // Применяем смещение к позиции (удобно для размещения над объектом)
        Vector3 finalPosition = worldPosition + offset;

        // Рисуем текст в 3D пространстве
        UnityEditor.Handles.Label(finalPosition, text, _labelStyle);
    }
#endif
}