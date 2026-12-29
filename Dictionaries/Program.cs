using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;

class DictionaryApp
{
    static string folder = "Dictionaries";

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Directory.CreateDirectory(folder);

        while (true)
        {
            Console.WriteLine("\n===== DICTIONARIES =====");
            Console.WriteLine("1. Create dictionary");
            Console.WriteLine("2. Open dictionary");
            Console.WriteLine("3. Exit");
            Console.Write("Choose: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CreateDictionary();
                    break;

                case "2":
                    OpenDictionary();
                    break;

                case "3":
                    return;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
        }
    }

    static string GetFileName(string name)
    {
        foreach (char c in Path.GetInvalidFileNameChars())
            name = name.Replace(c, '_');

        return Path.Combine(folder, name + ".json");
    }

    static Dictionary<string, List<string>> LoadDictionary(string path)
    {
        if (!File.Exists(path))
            return new Dictionary<string, List<string>>();

        string json = File.ReadAllText(path);

        return JsonSerializer.Deserialize<Dictionary<string, List<string>>>(json)
               ?? new Dictionary<string, List<string>>();
    }

    static void SaveDictionary(
        string path,
        Dictionary<string, List<string>> words)
    {
        string json = JsonSerializer.Serialize(
            words,
            new JsonSerializerOptions { WriteIndented = true });

        File.WriteAllText(path, json);
    }

    static void CreateDictionary()
    {
        Console.Write("Enter dictionary name/type: ");
        string name = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Invalid name!");
            return;
        }

        string path = GetFileName(name);

        if (File.Exists(path))
        {
            Console.WriteLine("Dictionary already exists!");
            return;
        }

        SaveDictionary(path, new Dictionary<string, List<string>>());

        Console.WriteLine("Dictionary created!");
    }

    static void OpenDictionary()
    {
        string[] files = Directory.GetFiles(folder, "*.json");

        if (files.Length == 0)
        {
            Console.WriteLine("No dictionaries available.");
            return;
        }

        Console.WriteLine("\nAvailable dictionaries:");

        for (int i = 0; i < files.Length; i++)
            Console.WriteLine($"{i + 1}. {Path.GetFileNameWithoutExtension(files[i])}");

        Console.WriteLine("0. Back");
        Console.Write("Choose dictionary: ");

        if (!int.TryParse(Console.ReadLine(), out int choice))
            return;

        if (choice == 0)
            return;

        if (choice < 1 || choice > files.Length)
            return;

        string path = files[choice - 1];

        DictionaryMenu(path);
    }

    static void DictionaryMenu(string path)
    {
        while (true)
        {
            Console.WriteLine($"\n===== {Path.GetFileNameWithoutExtension(path)} =====");
            Console.WriteLine("1. Add word");
            Console.WriteLine("2. Replace word");
            Console.WriteLine("3. Replace translation");
            Console.WriteLine("4. Delete word");
            Console.WriteLine("5. Delete translation");
            Console.WriteLine("6. Search translation");
            Console.WriteLine("7. Export word");
            Console.WriteLine("8. Show all words");
            Console.WriteLine("0. Back");
            Console.Write("Choose: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddWord(path);
                    break;

                case "2":
                    ReplaceWord(path);
                    break;

                case "3":
                    ReplaceTranslation(path);
                    break;

                case "4":
                    DeleteWord(path);
                    break;

                case "5":
                    DeleteTranslation(path);
                    break;

                case "6":
                    SearchWord(path);
                    break;

                case "7":
                    ExportWord(path);
                    break;

                case "8":
                    ShowAll(path);
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
        }
    }

    static void AddWord(string path)
    {
        var words = LoadDictionary(path);

        Console.Write("Enter word: ");
        string word = Console.ReadLine();

        Console.Write("Enter translation: ");
        string translation = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(word) ||
            string.IsNullOrWhiteSpace(translation))
        {
            Console.WriteLine("Fields cannot be empty!");
            return;
        }

        if (!words.ContainsKey(word))
            words[word] = new List<string>();

        if (!words[word].Contains(translation,
            StringComparer.OrdinalIgnoreCase))
        {
            words[word].Add(translation);
            SaveDictionary(path, words);
            Console.WriteLine("Word added!");
        }
        else
        {
            Console.WriteLine("Translation already exists!");
        }
    }

    static void ReplaceWord(string path)
    {
        var words = LoadDictionary(path);

        Console.Write("Enter old word: ");
        string oldWord = Console.ReadLine();

        if (!words.ContainsKey(oldWord))
        {
            Console.WriteLine("Word not found!");
            return;
        }

        Console.Write("Enter new word: ");
        string newWord = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(newWord) ||
            (words.ContainsKey(newWord) &&
             !oldWord.Equals(newWord, StringComparison.OrdinalIgnoreCase)))
        {
            Console.WriteLine("Invalid or existing word!");
            return;
        }

        var translations = words[oldWord];

        words.Remove(oldWord);
        words[newWord] = translations;

        SaveDictionary(path, words);

        Console.WriteLine("Word replaced!");
    }

    static void ReplaceTranslation(string path)
    {
        var words = LoadDictionary(path);

        Console.Write("Enter word: ");
        string word = Console.ReadLine();

        if (!words.ContainsKey(word))
        {
            Console.WriteLine("Word not found!");
            return;
        }

        ShowTranslations(words[word]);

        Console.Write("Enter translation number: ");

        if (!int.TryParse(Console.ReadLine(), out int index) ||
            index < 1 || index > words[word].Count)
            return;

        Console.Write("Enter new translation: ");
        string newTranslation = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(newTranslation))
            return;

        if (words[word].Where((t, i) => i != index - 1)
            .Any(t => t.Equals(newTranslation,
                StringComparison.OrdinalIgnoreCase)))
        {
            Console.WriteLine("Translation already exists!");
            return;
        }

        words[word][index - 1] = newTranslation;

        SaveDictionary(path, words);

        Console.WriteLine("Translation replaced!");
    }

    static void DeleteWord(string path)
    {
        var words = LoadDictionary(path);

        Console.Write("Enter word: ");
        string word = Console.ReadLine();

        if (words.Remove(word))
        {
            SaveDictionary(path, words);
            Console.WriteLine("Word and its translations deleted!");
        }
        else
        {
            Console.WriteLine("Word not found!");
        }
    }

    static void DeleteTranslation(string path)
    {
        var words = LoadDictionary(path);

        Console.Write("Enter word: ");
        string word = Console.ReadLine();

        if (!words.ContainsKey(word))
        {
            Console.WriteLine("Word not found!");
            return;
        }

        ShowTranslations(words[word]);

        if (words[word].Count <= 1)
        {
            Console.WriteLine("Cannot delete the last translation!");
            return;
        }

        Console.Write("Enter translation number: ");

        if (!int.TryParse(Console.ReadLine(), out int index) ||
            index < 1 || index > words[word].Count)
            return;

        words[word].RemoveAt(index - 1);

        SaveDictionary(path, words);

        Console.WriteLine("Translation deleted!");
    }

    static void SearchWord(string path)
    {
        var words = LoadDictionary(path);

        Console.Write("Enter word to search: ");
        string word = Console.ReadLine();

        var result = words.FirstOrDefault(
            x => x.Key.Equals(word, StringComparison.OrdinalIgnoreCase));

        if (result.Key == null)
        {
            Console.WriteLine("Word not found!");
            return;
        }

        Console.WriteLine($"\n{result.Key}:");

        foreach (string translation in result.Value)
            Console.WriteLine("- " + translation);
    }

    static void ExportWord(string path)
    {
        var words = LoadDictionary(path);

        Console.Write("Enter word: ");
        string word = Console.ReadLine();

        var result = words.FirstOrDefault(
            x => x.Key.Equals(word, StringComparison.OrdinalIgnoreCase));

        if (result.Key == null)
        {
            Console.WriteLine("Word not found!");
            return;
        }

        string fileName = "Export_" +
            Path.GetFileNameWithoutExtension(path) + ".txt";

        StringBuilder text = new StringBuilder();

        text.AppendLine("Word: " + result.Key);
        text.AppendLine("Translations:");

        foreach (string translation in result.Value)
            text.AppendLine("- " + translation);

        File.WriteAllText(fileName, text.ToString());

        Console.WriteLine("Export completed: " + fileName);
    }

    static void ShowAll(string path)
    {
        var words = LoadDictionary(path);

        if (words.Count == 0)
        {
            Console.WriteLine("Dictionary is empty!");
            return;
        }

        foreach (var item in words)
        {
            Console.WriteLine("\n" + item.Key + ":");

            foreach (string translation in item.Value)
                Console.WriteLine("- " + translation);
        }
    }

    static void ShowTranslations(List<string> translations)
    {
        for (int i = 0; i < translations.Count; i++)
            Console.WriteLine($"{i + 1}. {translations[i]}");
    }
}