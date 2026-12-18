using System;
using System.Collections.Generic;

int[,] board = new int[9, 9];
FillBoard(board);

bool[,] isFixed = new bool[9, 9];
RemoveNumbers(board, isFixed, 40);

while (!IsBoardFull(board))
{
    Console.Clear();
    Console.WriteLine("=== ИГРА СУДОКУ ===");
    Console.WriteLine("Введите 0 в качестве числа, чтобы очистить свою клетку.\n");

    PrintBoard(board);

    int row = ReadIntInRange("Номер строки (1-9): ", 1, 9) - 1;
    int col = ReadIntInRange("Номер столбца (1-9): ", 1, 9) - 1;
    int num = ReadIntInRange("Число (1-9, или 0 чтобы стереть): ", 0, 9);

    if (isFixed[row, col])
    {
        Console.WriteLine("Эту клетку менять нельзя! Она дана изначально.");
        Console.ReadKey();
        continue;
    }

    if (num == 0)
    {
        board[row, col] = 0;
        continue;
    }

    if (IsValidMove(board, row, col, num))
    {
        board[row, col] = num;
    }
    else
    {
        Console.WriteLine("Ошибка! Такое число уже есть в этой строке, столбце или квадрате 3x3.");
        Console.ReadKey();
    }
}

Console.Clear();
PrintBoard(board);
Console.WriteLine("\nПоздравляем! Вы полностью решили судоку!");

void PrintBoard(int[,] grid) // это метод, который рисует судоку в терминале
{
    Console.WriteLine("    1 2 3   4 5 6   7 8 9");
    Console.WriteLine("  +-------+-------+-------+");

    for (int r = 0; r < 9; r++)
    {
        Console.Write($"{r + 1} | ");

        for (int c = 0; c < 9; c++)
        {
            if (grid[r, c] == 0)
                Console.Write(". ");
            else
                Console.Write($"{grid[r, c]} ");

            if ((c + 1) % 3 == 0)
                Console.Write("| ");
        }

        Console.WriteLine();

        if ((r + 1) % 3 == 0)
            Console.WriteLine("  +-------+-------+-------+");
    }
}

int ReadIntInRange(string prompt, int min, int max)
{
    if (min > max)
        throw new ArgumentException("Минимум больше максимума");

    while (true)
    {
        Console.Write(prompt);
        string input = Console.ReadLine() ?? "";

        if (int.TryParse(input, out int value) && value >= min && value <= max)
        {
            return value;
        }

        Console.WriteLine($"Неверный ввод! Введите целое число от {min} до {max}.");
    }
}

bool IsValidMove(int[,] grid, int row, int col, int num)
{
    HashSet<int> usedNumbers = new HashSet<int>();

    for (int c = 0; c < 9; c++)
    {
        if (c != col && grid[row, c] != 0)
            usedNumbers.Add(grid[row, c]);
    }

    for (int r = 0; r < 9; r++)
    {
        if (r != row && grid[r, col] != 0)
            usedNumbers.Add(grid[r, col]);
    }

    int startRow = (row / 3) * 3;
    int startCol = (col / 3) * 3;

    for (int r = startRow; r < startRow + 3; r++)
    {
        for (int c = startCol; c < startCol + 3; c++)
        {
            if ((r != row || c != col) && grid[r, c] != 0)
                usedNumbers.Add(grid[r, c]);
        }
    }

    return !usedNumbers.Contains(num);
}

// метод генератор игрового поля
bool FillBoard(int[,] grid)
{
    Random rnd = new Random(); // создает случайные числа

    for (int r = 0; r < 9; r++)
    {
        for (int c = 0; c < 9; c++)
        {
            if (grid[r, c] == 0)
            {
                List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
                ShuffleList(numbers, rnd);

                foreach (int num in numbers)
                {
                    if (IsValidMove(grid, r, c, num))
                    {
                        grid[r, c] = num;

                        if (FillBoard(grid))
                            return true;

                        grid[r, c] = 0;
                    }
                }
                return false;
            }
        }
    }
    return true;
}

void RemoveNumbers(int[,] grid, bool[,] fixedCells, int emptyCount)
{
    Random rnd = new Random();

    List<int> rows = new List<int>();
    List<int> cols = new List<int>();

    for (int r = 0; r < 9; r++)
    {
        for (int c = 0; c < 9; c++)
        {
            rows.Add(r);
            cols.Add(c);
            fixedCells[r, c] = true;
        }
    }

    for (int i = rows.Count - 1; i > 0; i--)
    {
        int j = rnd.Next(i + 1);

        int tempRow = rows[i];
        rows[i] = rows[j];
        rows[j] = tempRow;

        int tempCol = cols[i];
        cols[i] = cols[j];
        cols[j] = tempCol;
    }

    for (int i = 0; i < emptyCount && i < rows.Count; i++)
    {
        int r = rows[i];
        int c = cols[i];
        grid[r, c] = 0;
        fixedCells[r, c] = false;
    }
}

void ShuffleList(List<int> list, Random rnd)
{
    for (int i = list.Count - 1; i > 0; i--)
    {
        int j = rnd.Next(i + 1);
        int temp = list[i];
        list[i] = list[j];
        list[j] = temp;
    }
}

bool IsBoardFull(int[,] grid)
{
    for (int r = 0; r < 9; r++)
    {
        for (int c = 0; c < 9; c++)
        {
            if (grid[r, c] == 0)
                return false;
        }
    }
    return true;
}
