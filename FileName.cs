using System;

class Program
{
    static void Main()
    {
        int choice;

        do
        {
            Console.WriteLine("\n========== STRING MENU ==========");
            Console.WriteLine("1. Input and print string");
            Console.WriteLine("2. Find length of string");
            Console.WriteLine("3. Separate characters");
            Console.WriteLine("4. Reverse string");
            Console.WriteLine("5. Count words");
            Console.WriteLine("6. Compare two strings");
            Console.WriteLine("7. Count alphabets, digits, special characters");
            Console.WriteLine("8. Count vowels and consonants");
            Console.WriteLine("9. Check substring exists");
            Console.WriteLine("10. Find substring position");
            Console.WriteLine("11. Check alphabet and case");
            Console.WriteLine("12. Count substring occurrences");
            Console.WriteLine("13. Insert substring");
            Console.WriteLine("0. Exit");

            Console.Write("\nEnter your choice: ");
            choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    InputAndPrint();
                    break;

                case 2:
                    FindLength();
                    break;

                case 3:
                    SeparateCharacters();
                    break;

                case 4:
                    ReverseString();
                    break;

                case 5:
                    CountWords();
                    break;

                case 6:
                    CompareStrings();
                    break;

                case 7:
                    CountCharacters();
                    break;

                case 8:
                    CountVowelsConsonants();
                    break;

                case 9:
                    CheckSubstring();
                    break;

                case 10:
                    FindSubstringPosition();
                    break;

                case 11:
                    CheckAlphabetCase();
                    break;

                case 12:
                    CountSubstringOccurrences();
                    break;

                case 13:
                    InsertSubstring();
                    break;

                case 0:
                    Console.WriteLine("Exit program.");
                    break;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }

        } while (choice != 0);
    }

    // 1
    static void InputAndPrint()
    {
        Console.Write("Enter a string: ");
        string str = Console.ReadLine();

        Console.WriteLine("String: " + str);
    }

    // 2
    static void FindLength()
    {
        Console.Write("Enter a string: ");
        string str = Console.ReadLine();

        int count = 0;

        foreach (char c in str)
        {
            count++;
        }

        Console.WriteLine("Length = " + count);
    }

    // 3
    static void SeparateCharacters()
    {
        Console.Write("Enter a string: ");
        string str = Console.ReadLine();

        foreach (char c in str)
        {
            Console.WriteLine(c);
        }
    }

    // 4
    static void ReverseString()
    {
        Console.Write("Enter a string: ");
        string str = Console.ReadLine();

        for (int i = str.Length - 1; i >= 0; i--)
        {
            Console.Write(str[i]);
        }

        Console.WriteLine();
    }

    // 5
    static void CountWords()
    {
        Console.Write("Enter a string: ");
        string str = Console.ReadLine();

        string[] words = str.Split(' ');

        Console.WriteLine("Total words: " + words.Length);
    }

    // 6
    static void CompareStrings()
    {
        Console.Write("Enter first string: ");
        string str1 = Console.ReadLine();

        Console.Write("Enter second string: ");
        string str2 = Console.ReadLine();

        bool same = true;

        if (str1.Length != str2.Length)
        {
            same = false;
        }
        else
        {
            for (int i = 0; i < str1.Length; i++)
            {
                if (str1[i] != str2[i])
                {
                    same = false;
                    break;
                }
            }
        }

        if (same)
            Console.WriteLine("Strings are equal");
        else
            Console.WriteLine("Strings are not equal");
    }

    // 7
    static void CountCharacters()
    {
        Console.Write("Enter a string: ");
        string str = Console.ReadLine();

        int alphabet = 0;
        int digit = 0;
        int special = 0;

        foreach (char c in str)
        {
            if (char.IsLetter(c))
                alphabet++;
            else if (char.IsDigit(c))
                digit++;
            else
                special++;
        }

        Console.WriteLine("Alphabets: " + alphabet);
        Console.WriteLine("Digits: " + digit);
        Console.WriteLine("Special characters: " + special);
    }

    // 8
    static void CountVowelsConsonants()
    {
        Console.Write("Enter a string: ");
        string str = Console.ReadLine().ToLower();

        int vowels = 0;
        int consonants = 0;

        foreach (char c in str)
        {
            if (char.IsLetter(c))
            {
                if ("aeiou".Contains(c))
                    vowels++;
                else
                    consonants++;
            }
        }

        Console.WriteLine("Vowels: " + vowels);
        Console.WriteLine("Consonants: " + consonants);
    }

    // 9
    static void CheckSubstring()
    {
        Console.Write("Enter main string: ");
        string str = Console.ReadLine();

        Console.Write("Enter substring: ");
        string sub = Console.ReadLine();

        if (str.Contains(sub))
            Console.WriteLine("Substring found");
        else
            Console.WriteLine("Substring not found");
    }

    // 10
    static void FindSubstringPosition()
    {
        Console.Write("Enter main string: ");
        string str = Console.ReadLine();

        Console.Write("Enter substring: ");
        string sub = Console.ReadLine();

        int pos = str.IndexOf(sub);

        Console.WriteLine("Position: " + pos);
    }

    // 11
    static void CheckAlphabetCase()
    {
        Console.Write("Enter a character: ");
        char ch = char.Parse(Console.ReadLine());

        if (char.IsLetter(ch))
        {
            if (char.IsUpper(ch))
                Console.WriteLine("Uppercase alphabet");
            else
                Console.WriteLine("Lowercase alphabet");
        }
        else
        {
            Console.WriteLine("Not an alphabet");
        }
    }

    // 12
    static void CountSubstringOccurrences()
    {
        Console.Write("Enter main string: ");
        string str = Console.ReadLine();

        Console.Write("Enter substring: ");
        string sub = Console.ReadLine();

        int count = 0;
        int index = 0;

        while ((index = str.IndexOf(sub, index)) != -1)
        {
            count++;
            index += sub.Length;
        }

        Console.WriteLine("Occurrences: " + count);
    }

    // 13
    static void InsertSubstring()
    {
        Console.Write("Enter main string: ");
        string str = Console.ReadLine();

        Console.Write("Enter target string: ");
        string target = Console.ReadLine();

        Console.Write("Enter insert string: ");
        string insert = Console.ReadLine();

        int pos = str.IndexOf(target);

        if (pos != -1)
        {
            str = str.Insert(pos, insert);
        }

        Console.WriteLine("Result: " + str);
    }
}