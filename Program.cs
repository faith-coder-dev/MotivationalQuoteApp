using System;

class Program
{
    static void Main()
    {
        // Array of motivational quotes
        string[] quotes = {
            "Believe you can and you're halfway there.",
            "Start where you are. Use what you have. Do what you can.",
            "Dream big. Start small. Act now.",
            "Success is not final; failure is not fatal.",
            "You are stronger than you think."
        };

        // Pick a random quote
        Random random = new Random();
        int index = random.Next(quotes.Length);

        // Print the quote
        Console.WriteLine("Your Quote for Today:");
        Console.WriteLine(quotes[index]);
    }
}
