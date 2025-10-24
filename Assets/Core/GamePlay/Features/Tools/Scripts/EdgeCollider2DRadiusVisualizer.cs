using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(EdgeCollider2D))]
public class EdgeCollider2DRadiusVisualizer : MonoBehaviour
{
    public Color edgeColor = new Color(0f, 1f, 0f, 0.9f);      // тонкая осевая линия
    public Color thickColor = new Color(1f, 0.92f, 0.016f, 0.7f); // «толстая» визуализация (капсула)
    public int circleSegments = 24; // сегменты для кругов и дуг

    public bool enabled;
    void OnDrawGizmos()
    {
        if (enabled == false)
        {
            return;
        }

        foreach (var ec in GetComponentsInChildren<EdgeCollider2D>())
        {
            var ptsLocal = ec.points;
            if (ptsLocal == null || ptsLocal.Length < 2) return;

            float r = Mathf.Max(0f, ec.edgeRadius / 120); // свойство Unity: «радиус вокруг ребра» [web:95]

            // Рисуем «тонкую» ось ребра
            Gizmos.color = edgeColor;
            for (int i = 0; i < ptsLocal.Length - 1; i++)
            {
                Vector3 a = transform.TransformPoint((Vector3)ptsLocal[i]);
                Vector3 b = transform.TransformPoint((Vector3)ptsLocal[i + 1]);
                Gizmos.DrawLine(a, b);
            }

            if (r <= 0f) return;

            Gizmos.color = thickColor;

            // Для каждого сегмента рисуем приближённую капсулу:
            // два параллельных смещённых ребра + полукруги на концах
            for (int i = 0; i < ptsLocal.Length - 1; i++)
            {
                Vector2 A = ptsLocal[i];
                Vector2 B = ptsLocal[i + 1];
                Vector2 dir = (B - A).normalized;
                if (dir.sqrMagnitude < 1e-6f) continue;

                Vector2 n = new Vector2(-dir.y, dir.x); // нормаль слева

                Vector3 A_L = transform.TransformPoint(A + n * r);
                Vector3 B_L = transform.TransformPoint(B + n * r);
                Vector3 A_R = transform.TransformPoint(A - n * r);
                Vector3 B_R = transform.TransformPoint(B - n * r);

                // Параллельные линии (приближение «внутренней/внешней» границы капсулы)
                Gizmos.DrawLine(A_L, B_L);
                Gizmos.DrawLine(A_R, B_R);

                // Полукруги на концах
                DrawHalfCircle(B, dir, n, r, true);  // на конце сегмента
                DrawHalfCircle(A, -dir, -n, r, true); // на начале сегмента
            }

            // В узлах со стыком двух сегментов дорисуем «скругляющую» дугу радиуса,
            // чтобы заполнить зазор между параллельными смещениями.
            for (int i = 1; i < ptsLocal.Length - 1; i++)
            {
                Vector2 P = ptsLocal[i];
                Vector2 prev = ptsLocal[i - 1];
                Vector2 next = ptsLocal[i + 1];

                Vector2 d0 = (P - prev).normalized;
                Vector2 d1 = (next - P).normalized;
                if (d0.sqrMagnitude < 1e-6f || d1.sqrMagnitude < 1e-6f) continue;

                Vector2 n0 = new Vector2(-d0.y, d0.x);
                Vector2 n1 = new Vector2(-d1.y, d1.x);

                // Две дуги: одна по «левой» стороне, другая по «правой», чтобы закрыть шов
                DrawJoinArc(P, n0, n1, r, +1); // левая оболочка
                DrawJoinArc(P, -n0, -n1, r, -1); // правая оболочка
            }
        }
    }

    void DrawHalfCircle(Vector2 centerLocal, Vector2 dir, Vector2 n, float r, bool transformToWorld)
    {
        // Полукруг от «левой» до «правой» стороны относительно направления dir
        // Стартовый угол — вдоль +n, конечный — вдоль -n (через сторону, ориентированную по dir)
        Vector2 c = centerLocal;
        float startAngle = Mathf.Atan2(n.y, n.x);         // +90° к dir
        float endAngle = Mathf.Atan2(-n.y, -n.x);         // -90° к dir

        // Определим ориентацию обхода так, чтобы дуга была «вокруг торца»
        // Для надёжности рисуем с шагом
        int segs = Mathf.Max(6, circleSegments);
        Vector3 prev = Vector3.zero;
        for (int i = 0; i <= segs; i++)
        {
            float t = i / (float)segs;
            float ang = Mathf.Lerp(startAngle, endAngle, t);
            Vector2 p = c + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * r;

            Vector3 w = transformToWorld ? transform.TransformPoint(p) : (Vector3)p;
            if (i > 0) Gizmos.DrawLine(prev, w);
            prev = w;
        }
    }

    void DrawJoinArc(Vector2 pivotLocal, Vector2 nFrom, Vector2 nTo, float r, int sideSign)
    {
        // Скругляющая дуга между двумя смещёнными нормалями в узле
        // sideSign: +1 для «левой» оболочки, -1 для «правой» (зеркально)
        float a0 = Mathf.Atan2(nFrom.y, nFrom.x);
        float a1 = Mathf.Atan2(nTo.y, nTo.x);

        // Нормализуем разницу углов в сторону кратчайшей дуги
        float delta = Mathf.DeltaAngle(a0 * Mathf.Rad2Deg, a1 * Mathf.Rad2Deg) * Mathf.Deg2Rad;

        // Для устойчивости направления дуги
        int segs = Mathf.Max(6, circleSegments);
        Vector3 prev = Vector3.zero;
        for (int i = 0; i <= segs; i++)
        {
            float t = i / (float)segs;
            float ang = a0 + delta * t;
            Vector2 p = pivotLocal + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * r * sideSign;
            Vector3 w = transform.TransformPoint(p);
            if (i > 0) Gizmos.DrawLine(prev, w);
            prev = w;
        }
    }
}
