using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

[RequireComponent(typeof(Camera))]
// This class handles the generation of spawn points around an enlarged game boundary.
public class SpawnPoints : MonoBehaviour
{
    public float spawnFromCenterDistance = 1.5f;
    public int spawnPointsCount = 10;

    public LayerMask enemyObstacleMask;
    // A list to store the generated spawn points.
    private List<Vector3> perimeterSpawnPoints = new List<Vector3>();
    private int lastUsedIndex = -1;

    [Obsolete]
    public Vector3 bossSpawnPoint;
    private float farPositionScale = 2;

    public Vector3 GetNextSpawnPoint()
    {
        if (perimeterSpawnPoints.Count == 0)
        {
            throw new InvalidOperationException(
                "No spawn points available. Ensure that the perimeter points are generated.");
        }

        Bounds bounds = gameBounds;
        Camera cam = Camera.main;
        Vector3 camPos = cam != null ? (Vector3)(Vector2)cam.transform.position : Vector3.zero;
        Vector3 position;
        int apptemts = 0;
        do
        {
            lastUsedIndex = (lastUsedIndex + 1) % perimeterSpawnPoints.Count;
            position = perimeterSpawnPoints[lastUsedIndex] + camPos;
            apptemts++;
            if (apptemts > 100)
            {
                position = perimeterSpawnPoints[lastUsedIndex] + camPos;
                break;
            }
        } while (bounds.Contains(position) == false || PointOnWater(position) == false);

        return position;
    }
    
    private bool PointOnWater(Vector3 position)
    {
        return Physics2D.OverlapPoint(position, enemyObstacleMask) == null;
    }


    public Vector3 GetNextFarSpawnPoint()
    {
        if (perimeterSpawnPoints.Count == 0)
        {
            throw new InvalidOperationException(
                "No spawn points available. Ensure that the perimeter points are generated.");
        }

        Bounds bounds = gameBounds;
        Camera cam = Camera.main;
        Vector3 camPos = cam != null ? (Vector3)(Vector2)cam.transform.position : Vector3.zero;
        Vector3 position;
        int iteration = 0;
        do
        {
            lastUsedIndex = (lastUsedIndex + 1) % perimeterSpawnPoints.Count;
            position = perimeterSpawnPoints[lastUsedIndex] * farPositionScale + camPos;
            if (iteration++ > 100)
            {
                position = perimeterSpawnPoints[lastUsedIndex] * farPositionScale + camPos;
                break;
            }
        } while (bounds.Contains(position) == false || PointOnWater(position) == false);

        return position;
    }

    private void Awake()
    {
        // Получаем исходные границы игры из класса Linker.
        Bounds initialBounds = GetOrthographicBounds(Camera.main);

        Vector3 newSize = new Vector3(initialBounds.size.x * (spawnFromCenterDistance * 1.4f),
            initialBounds.size.y * spawnFromCenterDistance, initialBounds.size.z);
        Bounds enlargedBounds = new Bounds(Vector3.zero, newSize);

        // Define the number of points to generate on each side of the perimeter.
        // Определяем количество точек для генерации на каждой стороне периметра.

        // Generate points along the perimeter.
        // Генерируем точки по периметру.
        GeneratePerimeterPoints(enlargedBounds, spawnPointsCount);

        bossSpawnPoint = perimeterSpawnPoints.OrderByDescending(p => p.y).First(p => p.x >= 0);
        bossSpawnPoint.x = 0;
        bossSpawnPoint.y += 10;

        Linker.nextSpawnPoint = GetNextSpawnPoint;
        Linker.nextFarSpawnPoint = GetNextFarSpawnPoint;
    }

    /// <summary>
    /// Возвращает объект Bounds, представляющий видимую область 2D-вида ортографической камеры.
    /// </summary>
    /// <param name="camera">Камера, для которой нужно вычислить границы.</param>
    /// <returns>Объект Bounds, представляющий видимую область.</returns>
    public static Bounds GetOrthographicBounds(Camera camera)
    {
        if (camera == null)
        {
            Debug.LogError("Камера не может быть null.");
            return new Bounds();
        }

        // Если камера не ортографическая, вернем пустые границы или обработаем ошибку
        if (!camera.orthographic)
        {
            Debug.LogWarning("Камера не ортографическая. Вычисление границ может быть неточным.");
            return new Bounds();
        }

        // Вычисляем половину высоты и ширины видимой области в мировых координатах
        float height = 2f * camera.orthographicSize;
        float width = height * camera.aspect;

        // Определяем центр видимой области
        Vector3 center = camera.transform.position;

        // Создаем и возвращаем объект Bounds
        return new Bounds(center, new Vector3(width, height, 0));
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
        pointsPerSide = Mathf.Max(2, pointsPerSide);
        float widthStep = bounds.size.x / (pointsPerSide - 1);
        float heightStep = bounds.size.y / (pointsPerSide - 1);

        // Get the corners of the enlarged bounds for easier calculations.
        // Получаем углы увеличенных границ для упрощения расчетов.
        Vector3 min = bounds.min;
        Vector3 max = bounds.max;

        float z = 0;
        // Add points for the top and bottom sides.
        // Добавляем точки для верхней и нижней сторон.
        for (int i = 0; i < pointsPerSide; i++)
        {
            float x = min.x + i * widthStep;
            perimeterSpawnPoints.Add(new Vector3(x, max.y, z)); // Top side
            //perimeterSpawnPoints.Add(new Vector3(x, min.y, z)); // Bottom side
        }

        // Add points for the left and right sides (excluding top corners to avoid duplicates).
        // Добавляем точки для левой и правой сторон (исключая верхние углы, чтобы избежать дубликатов).
        for (int i = pointsPerSide / 3; i < pointsPerSide - 1; i++)
        {
            float y = min.y + i * heightStep;
            perimeterSpawnPoints.Add(new Vector3(min.x, y, z)); // Left side
            perimeterSpawnPoints.Add(new Vector3(max.x, y, z)); // Right side
        }
    }

    private void OnDrawGizmos()
    {
        Camera cam = Camera.main;
        if (cam == null) return;
        Vector3 camPos = cam.transform.position;

        foreach (Vector3 spawnPoint in perimeterSpawnPoints)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(spawnPoint + camPos, 0.2f);
        }

        Gizmos.color = Color.red;
        Gizmos.DrawSphere(bossSpawnPoint, 0.5f);

        foreach (Vector3 spawnPoint in perimeterSpawnPoints)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawSphere(spawnPoint * farPositionScale + camPos, 0.8f);
        }
    }
}