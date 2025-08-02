// Written by: Evan Leahy
// Created: 2025/08/02

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

class Sandwich
{
    public int Number { get; set; }
    public string Meat { get; set; }
    public string Cheese { get; set; }
    public string Bread { get; set; }
    public string Sauce { get; set; }

    public override string ToString()
    {
        return $"{Number}: {Meat}, {Cheese}, {Bread}, {Sauce}";
    }
}

class Program
{
    static void Main()
    {
        string[] meats = { "ham", "turkey", "pastrami", "roast beef", "salami" };
        string[] cheeses = { "swiss", "cheddar", "american", "provolone", "pepper jack" };
        string[] breads = { "wheat", "sourdough", "hard roll", "rye", "white" };
        string[] sauces = { "guacamole", "yellow mustard", "BBQ sauce", "mayo", "honey mustard" };

        Console.Write("How many sandwiches would you like to generate? ");
        string input = Console.ReadLine();

        if (!int.TryParse(input, out int count) || count <= 0)
        {
            Console.WriteLine("Invalid number.");
            return;
        }

        Console.Write("Enter the name for your output files (no extension): ");
        string baseFileName = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(baseFileName))
        {
            Console.WriteLine("Invalid filename.");
            return;
        }

        string txtFile = $"{baseFileName}.txt";
        string jsonFile = $"{baseFileName}.json";

        List<Sandwich> sandwiches = new List<Sandwich>();
        Random rng = new Random();

        for (int i = 1; i <= count; i++)
        {
            sandwiches.Add(new Sandwich
            {
                Number = i,
                Meat = meats[rng.Next(meats.Length)],
                Cheese = cheeses[rng.Next(cheeses.Length)],
                Bread = breads[rng.Next(breads.Length)],
                Sauce = sauces[rng.Next(sauces.Length)]
            });
        }

        // Write TXT output
        using (StreamWriter writer = new StreamWriter(txtFile))
        {
            foreach (var sandwich in sandwiches)
            {
                writer.WriteLine(sandwich);
            }
        }

        // Write JSON output
        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(sandwiches, options);
        File.WriteAllText(jsonFile, json);

        Console.WriteLine($"Sandwiches written to: {txtFile} and {jsonFile}");
    }
}
