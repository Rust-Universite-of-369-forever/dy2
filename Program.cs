using System;
using System.Text.RegularExpressions;

class TrieNode
{
    public Dictionary<char, TrieNode> Children { get; } = new Dictionary<char, TrieNode>();
    public bool IsEndOfWord { get; set; }
}

class Trie
{
    private readonly TrieNode root = new TrieNode();

    public void Insert(string word)
    {
        if (string.IsNullOrEmpty(word)) return;

        TrieNode node = root;
        foreach (char c in word.ToLower()) 
        {
            if (!node.Children.ContainsKey(c))
            {
                node.Children[c] = new TrieNode();
            }
            node = node.Children[c];
        }
        node.IsEndOfWord = true;
    }

    public List<string> GetSuggestions(string prefix, int maxSuggestions = 10)
    {
        List<string> suggestions = new List<string>();
        if (string.IsNullOrEmpty(prefix)) return suggestions;

        TrieNode node = root;
        string lowerPrefix = prefix.ToLower();

        foreach (char c in lowerPrefix)
        {
            if (!node.Children.ContainsKey(c))
            {
                return suggestions; 
            }
            node = node.Children[c];
        }

        CollectWords(node, prefix, suggestions, maxSuggestions); 
        return suggestions;
    }

    private void CollectWords(TrieNode node, string currentWord, List<string> suggestions, int max)
    {
        if (suggestions.Count >= max) return;

        if (node.IsEndOfWord)
        {
            suggestions.Add(currentWord);
            if (suggestions.Count >= max) return;
        }

        foreach (var kvp in node.Children)
        {
            CollectWords(kvp.Value, currentWord + kvp.Key, suggestions, max);
            if (suggestions.Count >= max) return;
        }
    }
}
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("ВЫБЕРИТЕ ЗАДАНИЕ (1-3)");
        string choise = Console.ReadLine();

        if (string.IsNullOrEmpty(choise))
        {
            Console.WriteLine("Строка не должна быть пустой!");
        }
        switch (choise)
        {
            case "1":
                First_Task();

                break;

            case "2":
                Second_Task();

                break;

            case "3":
                Third_Task();

                break;
        }

    }
    static void First_Task()
    {
        Console.WriteLine("Введите ТОЛЬКО ОДНО слово: ");
        string word = Console.ReadLine();

        if (string.IsNullOrEmpty(word))
        {
            Console.WriteLine("Поле не может быть пустым!");
        }
        else if (is_Palindrom(word))
        {
            Console.WriteLine("true");
        }
        else if (!is_Palindrom(word))
        {
            Console.WriteLine("false");
        }

    }
    static void Second_Task()
    {
        Console.WriteLine("Введите строку: ");
        string str1 = Console.ReadLine();
        string[] str = str1.Split(' ');

        Console.WriteLine("Введите вторую строку: ");
        string str2 = Console.ReadLine();

        string str3 = Regex.Escape(str2);
        string res = Regex.Replace(str1, str3, m => $"({m.Value})");

        Console.WriteLine(res);
    }
    static void Third_Task()
    {
        Trie trie = new Trie();
        string filePath = "C:\\Users\\Руст\\source\\repos\\day 2\\day 2\\A big dictionary.txt";

        if (!File.Exists(filePath))
        {
            Console.WriteLine("Файл не найден!");
        }

        try
        {
            string[] words = File.ReadAllLines(filePath);
            int count = 0;

            foreach (string wordy in words)
            {
                string trimmed = wordy.Trim();
                if (!string.IsNullOrEmpty(trimmed))
                {
                    trie.Insert(trimmed);
                    count++;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: ошибка чтения файла{ex.Message}");
        }

        Console.WriteLine("Введите префикс: ");
        string prefix = Console.ReadLine().Trim();

        List<string> suggestions = trie.GetSuggestions(prefix, 10);

        Console.WriteLine("\n10 подходящих вариантов (или меньше, если их нет):");
        if (suggestions.Count == 0)
        {
            Console.WriteLine("Нет слов, начинающихся с данного префикса.");
        }
        else
        {
            foreach (string suggestion in suggestions)
            {
                Console.WriteLine(suggestion);
            }
        }
    }
    static bool is_Palindrom(string word)
    {
        int lenth = word.Length;
        for(int i = 0; i < lenth / 2; i++)
        {
            if(word[i] != word[lenth - 1 - i])
            {
                return false;
            }
        }
        return true;
    }
}
