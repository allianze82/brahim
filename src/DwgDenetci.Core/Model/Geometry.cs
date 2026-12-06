namespace DwgDenetci.Core.Model;

public readonly record struct Point2(double X, double Y);

public static class Geometry
{
    /// <summary>Çokgen alanı (shoelace), çizim birimi² cinsinden.</summary>
    public static double Area(IReadOnlyList<Point2> pts)
    {
        if (pts.Count < 3) return 0;
        double sum = 0;
        for (int i = 0; i < pts.Count; i++)
        {
            var a = pts[i];
            var b = pts[(i + 1) % pts.Count];
            sum += a.X * b.Y - b.X * a.Y;
        }
        return Math.Abs(sum) / 2.0;
    }

    /// <summary>
    /// Dışbükey zarfın minimum genişliği (rotating calipers yaklaşımı).
    /// Dikdörtgen odalarda kısa kenarı verir. L biçimli odalarda gerçek dar kısmı
    /// olduğundan büyük ölçebilir (bilinen sınırlama, bkz. CLAUDE.md).
    /// </summary>
    public static double MinWidth(IReadOnlyList<Point2> pts)
    {
        var hull = ConvexHull(pts);
        if (hull.Count < 3) return 0;

        double best = double.MaxValue;
        for (int i = 0; i < hull.Count; i++)
        {
            var a = hull[i];
            var b = hull[(i + 1) % hull.Count];
            double dx = b.X - a.X, dy = b.Y - a.Y;
            double len = Math.Sqrt(dx * dx + dy * dy);
            if (len < 1e-12) continue;

            double maxDist = 0;
            foreach (var p in hull)
            {
                double d = Math.Abs(dx * (p.Y - a.Y) - dy * (p.X - a.X)) / len;
                if (d > maxDist) maxDist = d;
            }
            if (maxDist < best) best = maxDist;
        }
        return best == double.MaxValue ? 0 : best;
    }

    public static bool Contains(IReadOnlyList<Point2> poly, Point2 p)
    {
        bool inside = false;
        for (int i = 0, j = poly.Count - 1; i < poly.Count; j = i++)
        {
            var a = poly[i];
            var b = poly[j];
            if ((a.Y > p.Y) != (b.Y > p.Y) &&
                p.X < (b.X - a.X) * (p.Y - a.Y) / (b.Y - a.Y) + a.X)
            {
                inside = !inside;
            }
        }
        return inside;
    }

    /// <summary>Andrew monotone chain.</summary>
    public static List<Point2> ConvexHull(IReadOnlyList<Point2> input)
    {
        var pts = input.Distinct().OrderBy(p => p.X).ThenBy(p => p.Y).ToList();
        if (pts.Count < 3) return pts;

        static double Cross(Point2 o, Point2 a, Point2 b) =>
            (a.X - o.X) * (b.Y - o.Y) - (a.Y - o.Y) * (b.X - o.X);

        var hull = new Point2[pts.Count * 2];
        int k = 0;
        for (int i = 0; i < pts.Count; i++)
        {
            while (k >= 2 && Cross(hull[k - 2], hull[k - 1], pts[i]) <= 0) k--;
            hull[k++] = pts[i];
        }
        for (int i = pts.Count - 2, t = k + 1; i >= 0; i--)
        {
            while (k >= t && Cross(hull[k - 2], hull[k - 1], pts[i]) <= 0) k--;
            hull[k++] = pts[i];
        }
        return hull.Take(k - 1).ToList();
    }
}
