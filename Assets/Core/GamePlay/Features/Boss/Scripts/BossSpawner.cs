using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// spawns bosses in a repeating loop, tracking both loop index and total count
/// </summary>
public class BossSpawner : MonoBehaviour
{
    public Vector3 bossSpawnPoint;
    // index into bosses[] for the boss just spawned
    public int LastSpawnedBossId;

    public Boss[] bosses;

    // wraps back to 0 when a loop finishes
    public int nextBossIndex;

    // total spawns across all loops (never wraps)
    public int SpawnedBossCount { get; private set; }
    // 1-based loop number, increments after array wraps
    public int CurrentLoop { get; private set; } = 1;
    public bool IsFinalBossInLoop => bosses != null && bosses.Length > 0 && LastSpawnedBossId == bosses.Length - 1;

    public void AdvanceToNextLoop()
    {
        if (bosses == null || bosses.Length == 0) return;
        if (nextBossIndex >= bosses.Length)
        {
            nextBossIndex = 0;
            CurrentLoop++;
        }
    }

    public Boss Spawn()
    {
        if (bosses == null || bosses.Length == 0)
        {
            Debug.LogError($"{nameof(BossSpawner)}: bosses array is empty.", this);
            return null;
        }

        AdvanceToNextLoop();
        LastSpawnedBossId = nextBossIndex++;
        SpawnedBossCount++;
        Boss boss = Instantiate(bosses[LastSpawnedBossId], bossSpawnPoint, Quaternion.identity);
        // NG+ loop scaling: tougher bosses on subsequent loops
        if (boss != null && CurrentLoop > 1 && boss.TryGetComponent(out Health health))
        {
            float hpMultiplier = 1f + 0.25f * (CurrentLoop - 1);
            health.ApplyMaxHealthMultiplier(hpMultiplier);
        }
        return boss;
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