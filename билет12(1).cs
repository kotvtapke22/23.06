using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Верхний регистр ===\n");
        
        // Примеры использования
        string[] words = { "hello", "world", "c#" };
        
        Console.WriteLine("Исходный массив: " + string.Join(", ", words));
        
        // Преобразуем все слова в верхний регистр
        string[] result = ToUpperArray(words);
        
        Console.WriteLine("В верхнем регистре: " + string.Join(", ", result));
        
        // Другие примеры
        Console.WriteLine("\n--- Другие примеры ---");
        
        string text = "hello world";
        Console.WriteLine($"Исходная строка: {text}");
        Console.WriteLine($"В верхнем регистре: {ToUpper(text)}");
        
        string mixed = "HeLLo WoRLd";
        Console.WriteLine($"\nИсходная строка: {mixed}");
        Console.WriteLine($"В верхнем регистре: {ToUpper(mixed)}");
        
        string numbers = "123 abc !@#";
        Console.WriteLine($"\nИсходная строка: {numbers}");
        Console.WriteLine($"В верхнем регистре: {ToUpper(numbers)}");
        
        // Запускаем один тест
        RunTest();
        
        Console.WriteLine("\n✅ Программа успешно завершена!");
    }
    
    /// <summary>
    /// Преобразует строку в верхний регистр
    /// </summary>
    static string ToUpper(string text)
    {
        if (text == null)
            throw new ArgumentNullException(nameof(text));
        
        return text.ToUpper();
    }
    
    /// <summary>
    /// Преобразует все строки в массиве в верхний регистр
    /// </summary>
    static string[] ToUpperArray(string[] words)
    {
        if (words == null)
            throw new ArgumentNullException(nameof(words));
        
        string[] result = new string[words.Length];
        for (int i = 0; i < words.Length; i++)
        {
            result[i] = words[i]?.ToUpper() ?? "";
        }
        return result;
    }
    
    /// <summary>
    /// Один тест для проверки работоспособности
    /// </summary>
    static void RunTest()
    {
        Console.WriteLine("\n=== Тест ===");
        
        // Тест: преобразование "hello" в "HELLO"
        string input = "hello";
        string expected = "HELLO";
        string actual = ToUpper(input);
        
        System.Diagnostics.Debug.Assert(actual == expected, 
            $"Ошибка! Ожидалось '{expected}', получено '{actual}'");
        
        Console.WriteLine($"✅ Тест пройден: '{input}' -> '{actual}'");
    }
}