# File-system-with-jason

A simple C# console application that reads/writes a JSON file of people and supports a basic name search via the console.

## Overview
The app (in `People_dealingWithFiles/Program.cs`) does the following:
- Prints a greeting.
- Loads and prints all people from a JSON file at a hard-coded path.
- Appends a new person ("Zezo") to the JSON file.
- Prompts for a name and prints the first matching person if found.

## Prerequisites
- .NET 6.0 SDK or later (project currently targets .NET 8 in compiled outputs)
- A JSON file containing an array of people at the path you configure

## Project Layout
- `People_dealingWithFiles/Program.cs`: Main program, person model, and JSON loader/writer.
- `People_dealingWithFiles/people.json`: Example data file (path in code may differ; update as needed).

## Configure the JSON Path
In `People_dealingWithFiles/Program.cs`, update the `path` variable to point to your local JSON file. Example:

```csharp
// People_dealingWithFiles/Program.cs
string path = @"E:\\Problems_Solver_Bootcamp\\VS_projects\\People_dealingWithFiles\\people.json";
```

Tips:
- Use a verbatim string (`@"..."`) or escape backslashes.
- Ensure the JSON file exists at that location before running.

## Expected JSON Schema
The application expects an array of person objects with these fields:

```json
[
  {
    "name": "Alice",
    "email": "alice@example.com",
    "city": "Seattle",
    "timestamp": "",
    "mac": "",
    "creditcard": "4111111111111111"
  },
  {
    "name": "Bob",
    "email": "bob@example.com",
    "city": "Portland",
    "timestamp": "",
    "mac": "",
    "creditcard": "5555555555554444"
  }
]
```

## Build and Run
From the repository root:

```bash
dotnet run --project People_dealingWithFiles
```

`dotnet run` will build the project automatically.

## What You Should See
- Prints each loaded person as:
  - `Name: <name>, Email: <email>, City: <city>, CreditCard: <creditcard>`
- Appends a new person named "Zezo" to the JSON file.
- Prompts: `Enter name to search:` and prints the first match or `Person not found`.

## Notes & Caveats
- The JSON file path is hard-coded; update it before running.
- The app reads and rewrites the whole file on each add; no concurrency control.
- Uses `System.Text.Json` for serialization.
- Search is case-sensitive and returns only the first exact match.
- Credit card values are printed in full (for demo purposes only).

## Ideas for Improvement
- Make the JSON path configurable (command-line args or `appsettings.json`).
- Add validation and error handling for missing/invalid files and data.
- Support case-insensitive and partial matching for search.
- Mask or avoid printing sensitive fields like credit card numbers.
