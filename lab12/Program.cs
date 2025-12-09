Console.WriteLine("Введите текст (ровно 12 символов, включая пробелы):");

string input = Console.ReadLine();

if (input.Length != 12)
{
    Console.WriteLine("Ошибка: необходимо ровно 12 символов.");
    return;
}

string[] words = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

Console.WriteLine("\nНайденные слова (как массивы символов):");

foreach (string word in words)
{
    char[] wordChars = word.ToCharArray();

    string[] charStrings = new string[wordChars.Length];
    for (int i = 0; i < wordChars.Length; i++)
    {
        charStrings[i] = $"'{wordChars[i]}'";
    }

    string joinedChars = string.Join(", ", charStrings);

    Console.WriteLine($"Слово: \"{word}\" -> Массив: [{joinedChars}]");
}