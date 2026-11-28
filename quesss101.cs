using System;
using System.Text;
using System.Collections.Generic;

public class Program23
{
    public string ProcessAndFormat(string input)
    {
        // Input Validation
        if (string.IsNullOrWhiteSpace(input))
        {
            return "";
        }

        // Space Normalization
        string[] words = input.Trim().Split(new char[] { ' ' },
                          StringSplitOptions.RemoveEmptyEntries);

        StringBuilder formattedBuilder = new StringBuilder();

        foreach (string word in words)
        {
            string lowerWord = word.ToLower();

            if (lowerWord.Length > 0)
            {
                formattedBuilder.Append(char.ToUpper(lowerWord[0]));

                if (lowerWord.Length > 1)
                {
                    formattedBuilder.Append(lowerWord.Substring(1));
                }
            }

            formattedBuilder.Append(" ");
        }

        string formattedText = formattedBuilder.ToString().Trim();

        // Call AnalyzeString
        return AnalyzeString(formattedText);
    }

    public string AnalyzeString(string text)
    {
        int vowels = 0;
        int consonants = 0;
        int digits = 0;

        string vowelSet = "AEIOUaeiou";

        // Character Analysis
        foreach (char ch in text)
        {
            if (char.IsLetter(ch))
            {
                if (vowelSet.Contains(ch))
                    vowels++;
                else
                    consonants++;
            }
            else if (char.IsDigit(ch))
            {
                digits++;
            }
        }

        // Reverse entire string manually
        char[] arr = text.ToCharArray();

        int left = 0;
        int right = arr.Length - 1;

        while (left < right)
        {
            char temp = arr[left];
            arr[left] = arr[right];
            arr[right] = temp;

            left++;
            right--;
        }

        string reversedEntire = new string(arr);

        // Reverse each word manually
        string[] reversedWords = reversedEntire.Split(' ');

        StringBuilder fullyReversedBuilder = new StringBuilder();

        foreach (string word in reversedWords)
        {
            char[] wordArr = word.ToCharArray();

            int i = 0;
            int j = wordArr.Length - 1;

            while (i < j)
            {
                char temp = wordArr[i];
                wordArr[i] = wordArr[j];
                wordArr[j] = temp;

                i++;
                j--;
            }

            fullyReversedBuilder.Append(new string(wordArr));
            fullyReversedBuilder.Append(" ");
        }

        string fullyReversedText = fullyReversedBuilder.ToString().Trim();

        // Longest Word Detection
        string[] words = text.Split(' ');
        string longestWord = "";

        foreach (string word in words)
        {
            if (word.Length > longestWord.Length)
            {
                longestWord = word;
            }
        }

        // Palindromic Word Detection
        List<string> palindromes = new List<string>();

        foreach (string word in words)
        {
            StringBuilder alphaOnly = new StringBuilder();

            foreach (char ch in word)
            {
                if (char.IsLetter(ch))
                {
                    alphaOnly.Append(char.ToLower(ch));
                }
            }

            string cleanWord = alphaOnly.ToString();

            if (cleanWord.Length > 0)
            {
                bool isPalindrome = true;

                int start = 0;
                int end = cleanWord.Length - 1;

                while (start < end)
                {
                    if (cleanWord[start] != cleanWord[end])
                    {
                        isPalindrome = false;
                        break;
                    }

                    start++;
                    end--;
                }

                if (isPalindrome)
                {
                    palindromes.Add(word);
                }
            }
        }

        string palindromeResult =
            palindromes.Count > 0 ? string.Join(", ", palindromes) : "None";

        // Output Construction
        StringBuilder result = new StringBuilder();

        result.AppendLine("Formatted Text: " + text);
        result.AppendLine("Fully Reversed Text: " + fullyReversedText);
        result.AppendLine("Vowels: " + vowels);
        result.AppendLine("Consonants: " + consonants);
        result.AppendLine("Digits: " + digits);
        result.AppendLine("Longest Word: " + longestWord);
        result.Append("Palindromic Words: " + palindromeResult);

        return result.ToString();
    }

    public static void Main(string[] args)
    {
        Program program = new Program();

        Console.WriteLine("Enter a sentence to analyze and format:");

        string input = Console.ReadLine();

        string result = program.ProcessAndFormat(input);

        if (string.IsNullOrEmpty(result))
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