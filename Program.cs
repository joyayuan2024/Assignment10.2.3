//Write a program in C# Sharp to find a string that starts and ends with a specific character.
//Test Data :
//The cities are : 'ROME','LONDON','NAIROBI','CALIFORNIA','ZURICH','NEW DELHI','AMSTERDAM','ABU DHABI','PARIS'
//Input starting character for the string : A
//Input ending character for the string : M
//Expected Output :
//The city starting with A and ending with M is : AMSTERDAM

using System;
using System.Linq;

namespace CityFinder
{
    class Program
    {
        static void Main(string[] args)
        {
            // Hardcoded list of city names
            string[] cities = { "ROME", "LONDON", "NAIROBI", "CALIFORNIA", "ZURICH", "NEW DELHI", "AMSTERDAM", "ABU DHABI", "PARIS" };

            // Input characters
            Console.Write("Input starting character for the string: ");
            char startChar = char.ToUpper(Console.ReadKey().KeyChar);
            Console.WriteLine();

            Console.Write("Input ending character for the string: ");
            char endChar = char.ToUpper(Console.ReadKey().KeyChar);
            Console.WriteLine();

            // LINQ query to find cities starting and ending with the given characters
            var matchingCities = from city in cities
                                 where city.StartsWith(startChar)
                                       && city.EndsWith(endChar)
                                 select city;

            // Display result
            Console.WriteLine();

            if (matchingCities.Any())
            {
                foreach (var city in matchingCities)
                {
                    Console.WriteLine($"The city starting with {startChar} and ending with {endChar} is : {city}");
                }
            }
            else
            {
                Console.WriteLine($"No city found starting with {startChar} and ending with {endChar}.");
            }

            Console.ReadLine();
        }
    }
}
