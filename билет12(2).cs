using System;

class Program
{
    static void Main()
    {
        int[] numbers = { 3, 7, 2, 9, 1 };
        
        Console.WriteLine("=== Поиск максимального значения ===\n");
        Console.WriteLine("Исходный массив: " + string.Join(", ", numbers));
        
        // Находим максимальное значение
        int max = FindMax(numbers);
        
        Console.WriteLine("Максимальное значение: " + max);
        
        // Дополнительные примеры
        Console.WriteLine("\n--- Другие примеры ---");
        
        int[] numbers2 = { 5, 10, 3, 8, 15, 1 };
        Console.WriteLine($"Массив: {string.Join(", ", numbers2)}");
        Console.WriteLine($"Максимум: {FindMax(numbers2)}");
        
        int[] numbers3 = { -5, -10, -3, -8, -1 };
        Console.WriteLine($"\nМассив: {string.Join(", ", numbers3)}");
        Console.WriteLine($"Максимум: {FindMax(numbers3)}");
        
        int[] numbers4 = { 100 };
        Console.WriteLine($"\nМассив: {string.Join(", ", numbers4)}");
        Console.WriteLine($"Максимум: {FindMax(numbers4)}");
        
        int[] numbers5 = { 5, 5, 5, 5, 5 };
        Console.WriteLine($"\nМассив: {string.Join(", ", numbers5)}");
        Console.WriteLine($"Максимум: {FindMax(numbers5)}");
        
        int[] numbers6 = { -1, -2, -3, -4, -5 };
        Console.WriteLine($"\nМассив: {string.Join(", ", numbers6)}");
        Console.WriteLine($"Максимум: {FindMax(numbers6)}");
    }
    
    /// <summary>
    /// Находит максимальное значение в массиве
    /// </summary>
    static int FindMax(int[] array)
    {
        if (array == null)
            throw new ArgumentNullException(nameof(array));
        
        if (array.Length == 0)
            throw new ArgumentException("Массив не может быть пустым");
        
        int max = array[0];
        
        for (int i = 1; i < array.Length; i++)
        {
            if (array[i] > max)
                max = array[i];
        }
        
        return max;
    }
}