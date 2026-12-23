static class QuietPlace
{
    // Условие: README.md, пункт 2.
    public static string QuietestSeat(char[,] plan)
    {
        int minNeighbors = int.MaxValue;
        string best = "нет";

        for (int r = 0; r < plan.GetLength(0); r++)
            for (int c = 0; c < plan.GetLength(1); c++)
                if (plan[r, c] == '.')
                {
                    int neighbors = Neighbors.CountNeighbors(plan, r, c);
                    if (neighbors < minNeighbors)
                    {
                        minNeighbors = neighbors;
                        best = $"ряд {r + 1}, место {c + 1}";
                    }
                }

        return best;
    }
}
