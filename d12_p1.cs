using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

class Program
{
    static void Main()
    {
        var region = new bool[4, 4];
        var shapes = new List<bool[,]>
        {
            new bool[,] // shape 1
            {
                { true, true },
                { true, true }
            },
            new bool[,] // shape 2
            {
                { true, true, true }
            }
        };

        Console.WriteLine(FitsAllShapes(region, shapes) ? "Fits" : "Does NOT fit");
    }

    static bool FitsAllShapes(bool[,] region, List<bool[,]> shapes)
    {
        var shapeVariants = shapes
            .Select(shape => GetAllUniqueOrientations(shape).ToList())
            .OrderByDescending(variants => variants[0].Cast<bool>().Count(b => b))
            .ToList();

        int height = region.GetLength(0);
        int width = region.GetLength(1);

        bool Backtrack(int idx)
        {
            if (idx == shapeVariants.Count)
                return true;

            foreach (var variant in shapeVariants[idx])
            {
                int vHeight = variant.GetLength(0);
                int vWidth = variant.GetLength(1);

                for (int x = 0; x <= height - vHeight; x++)
                {
                    for (int y = 0; y <= width - vWidth; y++)
                    {
                        if (CanPlace(region, variant, x, y))
                        {
                            PlaceShape(region, variant, x, y, true);
                            if (Backtrack(idx + 1))
                                return true;
                            PlaceShape(region, variant, x, y, false);
                        }
                    }
                }
            }
            return false;
        }

        return Backtrack(0);
    }

    static HashSet<bool[,]> GetAllUniqueOrientations(bool[,] shape)
    {
        var set = new HashSet<string>();
        var result = new HashSet<bool[,]>(new ArrayComparer());

        for (int flip = 0; flip < 2; flip++)
        {
            bool[,] s = flip == 1 ? FlipHorizontally(shape) : shape;

            for (int rot = 0; rot < 4; rot++)
            {
                if (set.Add(ArrayToString(s)))
                    result.Add((bool[,])s.Clone());
                s = Rotate90(s);
            }
        }
        return result;
    }

    static bool[,] Rotate90(bool[,] a)
    {
        int m = a.GetLength(0), n = a.GetLength(1);
        var r = new bool[n, m];
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++)
                r[j, m - 1 - i] = a[i, j];
        return r;
    }

    static bool[,] FlipHorizontally(bool[,] a)
    {
        int m = a.GetLength(0), n = a.GetLength(1);
        var r = new bool[m, n];
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++)
                r[i, n - 1 - j] = a[i, j];
        return r;
    }

    static bool CanPlace(bool[,] region, bool[,] shape, int x, int y)
    {
        int sh = shape.GetLength(0), sw = shape.GetLength(1);
        for (int i = 0; i < sh; i++)
            for (int j = 0; j < sw; j++)
                if (shape[i, j] && region[x + i, y + j])
                    return false;
        return true;
    }

    static void PlaceShape(bool[,] region, bool[,] shape, int x, int y, bool value)
    {
        int sh = shape.GetLength(0), sw = shape.GetLength(1);
        for (int i = 0; i < sh; i++)
            for (int j = 0; j < sw; j++)
                if (shape[i, j])
                    region[x + i, y + j] = value;
    }

    static string ArrayToString(bool[,] a)
    {
        int m = a.GetLength(0), n = a.GetLength(1);
        var sb = new StringBuilder();
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++)
                sb.Append(a[i, j] ? '1' : '0');
        sb.Append(':').Append(m).Append('x').Append(n);
        return sb.ToString();
    }

    class ArrayComparer : IEqualityComparer<bool[,]>
    {
        public bool Equals(bool[,] a, bool[,] b) => ArrayToString(a) == ArrayToString(b);
        public int GetHashCode(bool[,] obj) => ArrayToString(obj).GetHashCode();
    }
}