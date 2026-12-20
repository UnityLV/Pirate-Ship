using UnityEngine;
using UnityEngine.Serialization;

[ExecuteAlways]
[RequireComponent(typeof(EdgeCollider2D))]
public class EdgeCollider2DRadiusVisualizer : MonoBehaviour
{
    public Color edgeColor = new Color(0f, 1f, 0f, 0.9f);      // тонкая осевая линия
    public Color thickColor = new Color(1f, 0.92f, 0.016f, 0.7f); // «толстая» визуализация (капсула)
    public int circleSegments = 24; // сегменты для кругов и дуг

    [FormerlySerializedAs("enabled")]
    public bool drawVisualizer;

    void OnDrawGizmos()
    {
        if (!drawVisualizer)
        {
            return;
        }

        foreach (var ec in GetComponentsInChildren<EdgeCollider2D>())
        {
            var ptsLocal = ec.points;
            if (ptsLocal == null || ptsLocal.Length < 2) continue;

            Transform ecTransform = ec.transform;
            Vector2 offset = ec.offset;
            float r = Mathf.Max(0f, ec.edgeRadius);

            // Рисуем «тонкую» ось ребра
            Gizmos.color = edgeColor;
            for (int i = 0; i < ptsLocal.Length - 1; i++)
            {
                Vector3 a = ecTransform.TransformPoint(ptsLocal[i] + offset);
                Vector3 b = ecTransform.TransformPoint(ptsLocal[i + 1] + offset);
                Gizmos.DrawLine(a, b);
            }

            if (r <= 0f) continue;

            Gizmos.color = thickColor;

            // Для каждого сегмента рисуем приближённую капсулу:
            // два параллельных смещённых ребра + полукруги на концах
            for (int i = 0; i < ptsLocal.Length - 1; i++)
            {
                Vector2 A = ptsLocal[i] + offset;
                Vector2 B = ptsLocal[i + 1] + offset;
                Vector2 dir = (B - A).normalized;
                if (dir.sqrMagnitude < 1e-6f) continue;

                Vector2 n = new Vector2(-dir.y, dir.x); // нормаль слева

                Vector3 A_L = ecTransform.TransformPoint(A + n * r);
                Vector3 B_L = ecTransform.TransformPoint(B + n * r);
                Vector3 A_R = ecTransform.TransformPoint(A - n * r);
                Vector3 B_R = ecTransform.TransformPoint(B - n * r);

                // Параллельные линии (приближение «внутренней/внешней» границы капсулы)
                Gizmos.DrawLine(A_L, B_L);
                Gizmos.DrawLine(A_R, B_R);

                // Полукруги на концах
                DrawHalfCircle(ecTransform, B, dir, n, r);  // на конце сегмента
                DrawHalfCircle(ecTransform, A, -dir, -n, r); // на начале сегмента
            }

            // В узлах со стыком двух сегментов дорисуем «скругляющую» дугу радиуса,
            // чтобы заполнить зазор между параллельными смещениями.
            for (int i = 1; i < ptsLocal.Length - 1; i++)
            {
                Vector2 P = ptsLocal[i] + offset;
                Vector2 prev = ptsLocal[i - 1] + offset;
                Vector2 next = ptsLocal[i + 1] + offset;

                Vector2 d0 = (P - prev).normalized;
                Vector2 d1 = (next - P).normalized;
                if (d0.sqrMagnitude < 1e-6f || d1.sqrMagnitude < 1e-6f) continue;

                Vector2 n0 = new Vector2(-d0.y, d0.x);
                Vector2 n1 = new Vector2(-d1.y, d1.x);

                // Две дуги: одна по «левой» стороне, другая по «правой», чтобы закрыть шов
                DrawJoinArc(ecTransform, P, n0, n1, r); // левая оболочка
                DrawJoinArc(ecTransform, P, -n0, -n1, r); // правая оболочка
            }
        }
    }

    void DrawHalfCircle(Transform ecTransform, Vector2 centerLocal, Vector2 dir, Vector2 n, float r)
    {
        float startAngle = Mathf.Atan2(n.y, n.x);
        float midAngle = Mathf.Atan2(dir.y, dir.x);
        float endAngle = Mathf.Atan2(-n.y, -n.x);

        float delta = Mathf.DeltaAngle(startAngle * Mathf.Rad2Deg, endAngle * Mathf.Rad2Deg) * Mathf.Deg2Rad;
        float toMid = Mathf.DeltaAngle(startAngle * Mathf.Rad2Deg, midAngle * Mathf.Rad2Deg) * Mathf.Deg2Rad;
        // Rotate from +n toward -n through +dir (not -dir)
        float sweep = toMid >= 0f ? Mathf.PI : -Mathf.PI;
        if (Mathf.Sign(delta) == Mathf.Sign(sweep) && Mathf.Abs(delta) > 0.01f)
        {
            sweep = Mathf.Sign(toMid) * Mathf.PI;
        }

        int segs = Mathf.Max(6, circleSegments);
        Vector3 prev = Vector3.zero;
        for (int i = 0; i <= segs; i++)
        {
            float t = i / (float)segs;
            float ang = startAngle + sweep * t;
            Vector2 p = centerLocal + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * r;

            Vector3 w = ecTransform.TransformPoint(p);
            if (i > 0) Gizmos.DrawLine(prev, w);
            prev = w;
        }
    }

    void DrawJoinArc(Transform ecTransform, Vector2 pivotLocal, Vector2 nFrom, Vector2 nTo, float r)
    {
        float a0 = Mathf.Atan2(nFrom.y, nFrom.x);
        float a1 = Mathf.Atan2(nTo.y, nTo.x);

        float delta = Mathf.DeltaAngle(a0 * Mathf.Rad2Deg, a1 * Mathf.Rad2Deg) * Mathf.Deg2Rad;

        int segs = Mathf.Max(6, circleSegments);
        Vector3 prev = Vector3.zero;
        for (int i = 0; i <= segs; i++)
        {
            float t = i / (float)segs;
            float ang = a0 + delta * t;
            Vector2 p = pivotLocal + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * r;
            Vector3 w = ecTransform.TransformPoint(p);
            if (i > 0) Gizmos.DrawLine(prev, w);
            prev = w;
        }
    }
}
