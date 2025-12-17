using System;
using System.Collections.Generic;

class Program
{    static void Main()
    {
        // Quote categories with author attributions
        Dictionary<string, string[]> quoteCategories = new Dictionary<string, string[]>
        {
            { "Motivation", new[] {
                "Believe you can and you're halfway there. - Theodore Roosevelt",
                "Start where you are. Use what you have. Do what you can. - Arthur Ashe",
                "You are stronger than you think. - Unknown"
            }},
            { "Success", new[] {
                "Dream big. Start small. Act now. - Unknown",
                "Success is not final; failure is not fatal. - Winston Churchill",
                "Success is walking from failure to failure with no loss of enthusiasm. - Winston Churchill"
            }},
            { "Perseverance", new[] {
                "It does not matter how slowly you go as long as you do not stop. - Confucius",
                "The only way to do great work is to love what you do. - Steve Jobs",
                "Fall seven times, stand up eight. - Japanese Proverb"
            }}
        };

        Random random = new Random();
        bool continueLoop = true;

        while (continueLoop)
        {
            // Display category options
            Console.WriteLine("\n=== Motivational Quote Generator ===");
            Console.WriteLine("Choose a category:");
            Console.WriteLine("1. Motivation");
            Console.WriteLine("2. Success");
            Console.WriteLine("3. Perseverance");
            Console.Write("Enter your choice (1-3): ");

            string choice = Console.ReadLine();
            string selectedCategory = "";

            // Map user input to category
            switch (choice)
            {
                case "1":
                    selectedCategory = "Motivation";
                    break;
                case "2":
                    selectedCategory = "Success";
                    break;
                case "3":
                    selectedCategory = "Perseverance";
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please enter 1, 2, or 3.");
                    continue;
            }

            // Get random quote from selected category
            string[] categoryQuotes = quoteCategories[selectedCategory];
            int index = random.Next(categoryQuotes.Length);

            // Display the quote
            Console.WriteLine($"\n--- Your {selectedCategory} Quote ---");
            Console.WriteLine($"\"{categoryQuotes[index]}\"");

            // Ask for another quote
            Console.Write("\nWould you like another quote? (Y/N): ");
            string response = Console.ReadLine()?.ToUpper();

            if (response != "Y")
            {
                Console.WriteLine("\nThank you for using the Motivational Quote Generator. Stay motivated!");
                continueLoop = false;
            }
        }
    }
}
