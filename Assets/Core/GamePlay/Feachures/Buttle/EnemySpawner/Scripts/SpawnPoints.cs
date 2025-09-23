using System;
using System.Collections.Generic;
using UnityEngine;

// This class handles the generation of spawn points around an enlarged game boundary.
public class SpawnPoints : MonoBehaviour
{
    public int spawnPointsCount = 10;

    // A list to store the generated spawn points.
    public List<Vector3> perimeterSpawnPoints = new List<Vector3>();
    private int lastUsedIndex = -1;

    public Vector3 GetNextSpawnPoint()
    {
        if (perimeterSpawnPoints.Count == 0)
        {
            throw new InvalidOperationException(
                "No spawn points available. Ensure that the perimeter points are generated.");
        }

        return perimeterSpawnPoints[lastUsedIndex = lastUsedIndex++ % perimeterSpawnPoints.Count];
    }

    private async void Awake()
    {
        while (Linker.gameBounds == null)
        {
            await Awaitable.NextFrameAsync();
        }

        // Get the initial game bounds from the Linker class.
        // Получаем исходные границы игры из класса Linker.
        Bounds initialBounds = Linker.gameBounds;

        // Calculate the new, larger bounds. We increase the size by 10% (1.1f).
        // Вычисляем новые, увеличенные границы. Увеличиваем размер на 10% (1.1f).
        Vector3 newSize = initialBounds.size * 1.1f;
        Bounds enlargedBounds = new Bounds(initialBounds.center, newSize);

        // Define the number of points to generate on each side of the perimeter.
        // Определяем количество точек для генерации на каждой стороне периметра.

        // Generate points along the perimeter.
        // Генерируем точки по периметру.
        GeneratePerimeterPoints(enlargedBounds, spawnPointsCount);

        Linker.nextSpawnPoint = GetNextSpawnPoint;
    }

    /// <summary>
    /// Generates points along the perimeter of a given bounds object and adds them to the list.
    /// </summary>
    /// <param name="bounds">The bounds to generate points around.</param>
    /// <param name="pointsPerSide">The number of points for each side.</param>
    private void GeneratePerimeterPoints(Bounds bounds, int pointsPerSide)
    {
        // Clear the previous points just in case.
        // Очищаем предыдущие точки на всякий случай.
        perimeterSpawnPoints.Clear();

        // Calculate the step size between points on each side.
        // Вычисляем размер шага между точками на каждой стороне.
        float widthStep = bounds.size.x / (pointsPerSide - 1);
        float heightStep = bounds.size.y / (pointsPerSide - 1);

        // Get the corners of the enlarged bounds for easier calculations.
        // Получаем углы увеличенных границ для упрощения расчетов.
        Vector3 min = bounds.min;
        Vector3 max = bounds.max;

        // Add points for the top and bottom sides.
        // Добавляем точки для верхней и нижней сторон.
        for (int i = 0; i < pointsPerSide; i++)
        {
            float x = min.x + i * widthStep;
            perimeterSpawnPoints.Add(new Vector3(x, max.y, 0)); // Top side
            perimeterSpawnPoints.Add(new Vector3(x, min.y, 0)); // Bottom side
        }

        // Add points for the left and right sides (excluding corners to avoid duplicates).
        // Добавляем точки для левой и правой сторон (исключая углы, чтобы избежать дубликатов).
        for (int i = 1; i < pointsPerSide - 1; i++)
        {
            float y = min.y + i * heightStep;
            perimeterSpawnPoints.Add(new Vector3(min.x, y, 0)); // Left side
            perimeterSpawnPoints.Add(new Vector3(max.x, y, 0)); // Right side
        }
    }

    private void OnDrawGizmos()
    {
        foreach (Vector3 spawnPoint in perimeterSpawnPoints)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(spawnPoint, 0.2f);
        }
    }
}