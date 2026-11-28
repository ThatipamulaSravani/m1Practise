using System;
using System.Text;
using System.Collections.Generic;

public class Program1
{
    public string ProcessAndFormat(string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return "";
        }

        input = input.Trim();

        StringBuilder normalized = new StringBuilder();
        bool spaceFound = false;

        foreach (char ch in input)
        {
            if (ch == ' ')
            {
                if (!spaceFound)
                {
                    normalized.Append(ch);
                    spaceFound = true;
                }
            }
            else
            {
                normalized.Append(ch);
                spaceFound = false;
            }
        }

        string temp = normalized.ToString().ToLower();

        string[] words = temp.Split(' ');

        StringBuilder formatted = new StringBuilder();

        for (int i = 0; i < words.Length; i++)
        {
            if (words[i].Length > 0)
            {
                formatted.Append(char.ToUpper(words[i][0]));

                if (words[i].Length > 1)
                {
                    formatted.Append(words[i].Substring(1));
                }
            }

            if (i < words.Length - 1)
            {
                formatted.Append(" ");
            }
        }

        return AnalyzeString(formatted.ToString());
    }

    public string AnalyzeString(string text)
    {
        int vowels = 0;
        int consonants = 0;
        int digits = 0;

        foreach (char ch in text)
        {
            if (char.IsLetter(ch))
            {
                char c = char.ToLower(ch);

                if (c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u')
                    vowels++;
                else
                    consonants++;
            }
            else if (char.IsDigit(ch))
            {
                digits++;
            }
        }

        string[] words = text.Split(' ');

        string longestWord = words[0];

        foreach (string word in words)
        {
            if (word.Length > longestWord.Length)
            {
                longestWord = word;
            }
        }

        StringBuilder reversedText = new StringBuilder();

        for (int i = words.Length - 1; i >= 0; i--)
        {
            string word = words[i];

            for (int j = word.Length - 1; j >= 0; j--)
            {
                reversedText.Append(word[j]);
            }

            if (i > 0)
            {
                reversedText.Append(" ");
            }
        }

        List<string> palindromeList = new List<string>();

        foreach (string word in words)
        {
            string cleanWord = "";

            foreach (char ch in word)
            {
                if (char.IsLetter(ch))
                {
                    cleanWord += char.ToLower(ch);
                }
            }

            if (cleanWord.Length > 1)
            {
                bool isPalindrome = true;

                int left = 0;
                int right = cleanWord.Length - 1;

                while (left < right)
                {
                    if (cleanWord[left] != cleanWord[right])
                    {
                        isPalindrome = false;
                        break;
                    }

                    left++;
                    right--;
                }

                if (isPalindrome)
                {
                    palindromeList.Add(word);
                }
            }
        }

        string palindromeWords;

        if (palindromeList.Count == 0)
        {
            palindromeWords = "None";
        }
        else
        {
            palindromeWords = string.Join(", ", palindromeList);
        }

        StringBuilder result = new StringBuilder();

        result.AppendLine("Formatted Text: " + text);
        result.AppendLine("Fully Reversed Text: " + reversedText.ToString());
        result.AppendLine("Vowels: " + vowels);
        result.AppendLine("Consonants: " + consonants);
        result.AppendLine("Digits: " + digits);
        result.AppendLine("Longest Word: " + longestWord);
        result.Append("Palindromic Words: " + palindromeWords);

        return result.ToString();
    }

    public static void Main(string[] args)
    {
        Console.WriteLine("Enter a sentence to analyze and format:");

        string input = Console.ReadLine();

        Program obj = new Program();

        string result = obj.ProcessAndFormat(input);

        if (result == "")
        {
            Console.WriteLine("Invalid string");
        }
        else
        {
            Console.WriteLine("Results:");
            Console.WriteLine(result);
        }
    }
}