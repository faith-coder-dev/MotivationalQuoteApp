# Motivational Quote App

A simple C# console application that displays a random motivational quote each time it runs.

## Description

This application provides daily motivation by displaying a randomly selected quote from a collection of inspiring messages. Perfect for starting your day with a boost of positivity!

## Features

- **Random Quote Selection**: Displays a different motivational quote each time the program runs
- **Simple & Lightweight**: Minimal console application with no external dependencies
- **Easy to Extend**: Add more quotes to the collection to expand the motivational library

## Getting Started

### Prerequisites

- .NET 8.0 or higher

### Building the Project

```bash
dotnet build
```

### Running the Application

```bash
dotnet run
```

## Quote Collection

The app currently includes the following motivational quotes:

1. "Believe you can and you're halfway there."
2. "Start where you are. Use what you have. Do what you can."
3. "Dream big. Start small. Act now."
4. "Success is not final; failure is not fatal."
5. "You are stronger than you think."

## Adding New Quotes

To add more motivational quotes, edit the `quotes` array in `Program.cs`:

```csharp
string[] quotes = {
    "Existing quote...",
    "Your new quote here...",
    // Add more quotes as needed
};
```

## Output Example

```
Your Quote for Today:
Dream big. Start small. Act now.
```

## Technologies Used

- **Language**: C#
- **Framework**: .NET 8.0
- **Project Type**: Console Application

## License

This project is provided as-is for educational and personal use.
