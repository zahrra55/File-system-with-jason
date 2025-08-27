using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
//using System.Text.Json.Serialization;


namespace People_dealingWithFiles
{
    class Program
    {
        static void Main(string[] args)
        {
        string path = @"E:\\Problems_Solver_Bootcamp\\VS_projects\\People_dealingWithFiles\\people.json";

        Console.WriteLine("Hello!");
            List<Person> people = JasonLoader.LoadPeople(path);
            foreach (var person in people)
            {
                Console.WriteLine($"Name: {person.name}, Email: {person.email}, City: {person.city}, CreditCard: {person.creditcard}");
            }
            JasonLoader.AddPerson(path, new Person
            {
                name = "Zezo",
                email = "zezo@gmail.com",
                city = "Baghdad",
                timestamp = "",
                mac = "",
                creditcard = "123456789"
            } );
            JasonLoader.SearchPerson(path);
            Console.ReadLine();

        }
        class Person
        {
            public string name { get; set; }
            public string email { get; set; }
            public string city { get; set; }
            public string timestamp { get; set; }
            public string mac { get; set; }
            public string creditcard { get; set; }
        }
        class JasonLoader
        {
            public static List<Person> LoadPeople(string path)
            {
                // load  every person from json file
                string jsonString = System.IO.File.ReadAllText(path);
                List<Person> people = JsonSerializer.Deserialize<List<Person>>(jsonString);
                return people;

            }
            public static void AddPerson(string path, Person person)
            {
                List<Person> people = LoadPeople(path);
                people.Add(person);
                string jsonString = JsonSerializer.Serialize(people);
                System.IO.File.WriteAllText(path, jsonString);
            }
            public static void SearchPerson(string path)
            {                 
                List<Person> people = LoadPeople(path);
                Console.WriteLine("Enter name to search:");
                string name = Console.ReadLine();
                var person = people.FirstOrDefault(p => p.name == name);
                if (person != null)
                {
                    Console.WriteLine($"Name: {person.name}, Email: {person.email}, City: {person.city}, CreditCard: {person.creditcard}");
                }
                else
                {
                    Console.WriteLine("Person not found");
                }
            }
        }
    }
}