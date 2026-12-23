static class Neighbors
{
    // Условие: README.md, пункт 1.
    public static int CountNeighbors(char[,] plan, int row, int col) // ищем сколько занятых мест вокруг включая диагонали
    {
        int count = 0;
        for (int r = row - 1; r <= row + 1; r++) // проверяет ряд выше, наш ряд и ряд ниже
            for (int c = col - 1; c <= col + 1; c++) // проверяет столбец левее, наш столбец и столбец правее 
            {
                if (r == row && c == col)
                    continue; //пропускаем саму клетку где мы находимся
                if (r >= 0 && r < plan.GetLength(0) && c >= 0 && c < plan.GetLength(1) && plan[r, c] == 'X') // не выше верхнего, не ниже нижнего, не левее левого, не правее правого края
                    count++; // проверяем является ли место X, то есть занятым, если да, то увеличиваем счетчик.
            }
        return count;
    }
}
