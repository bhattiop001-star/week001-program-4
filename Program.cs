using System;

class Program
{
    static void Main()
    {
        // 1. Prompt for Name
        Console.Write("Enter your name: ");
        string name = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Invalid name. Please try again.");
            return;
        }

        // 2. Prompt for Age
        Console.Write("Enter your age: ");
        string ageText = Console.ReadLine()?.Trim();
        if (!int.TryParse(ageText, out int age) || age < 0 || age > 120)
        {
            Console.WriteLine("Invalid age. Please enter a number between 0 and 120.");
            return;
        }

        // 3. Prompt for City
        Console.Write("Enter your city: ");
        string city = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(city))
        {
            Console.WriteLine("Invalid city. Please try again.");
            return;
        }

        // 4. Print labeled profile
        Console.WriteLine("\n--- Profile Summary ---");
        Console.WriteLine($"Name : {name}");
        Console.WriteLine($"Age  : {age}");
        Console.WriteLine($"City : {city}");

        // Stretch idea: Add initials
        string initials = GetInitials(name);
        Console.WriteLine($"Initials: {initials}");

        // Stretch idea: Greeting
        Console.WriteLine($"Hello {name} from {city}, age {age}! Welcome!");
    }

    static string GetInitials(string fullName)
    {
        string[] parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        string initials = "";
        foreach (var part in parts)
        {
            initials += char.ToUpper(part[0]);
        }
        return initials;
    }
}