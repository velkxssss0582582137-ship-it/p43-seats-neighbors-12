static class DoorPlace
{
    // Условие: README.md, пункт 3.
    public static string NearestToDoor(char[,] plan, int doorRow, int doorCol)
    {
        int minDist = int.MaxValue;
        string best = "нет";

        for (int r = 0; r < plan.GetLength(0); r++)
            for (int c = 0; c < plan.GetLength(1); c++)
                if (plan[r, c] == '.')
                {
                    int dist = Math.Abs(r - doorRow) + Math.Abs(c - doorCol);
                    if (dist < minDist)
                    {
                        minDist = dist;
                        best = $"ряд {r + 1}, место {c + 1}";
                    }
                }

        return best;
    }
}
