/**
 * Short program to look at the Liskov Substitution Principle
 * 
 * http://en.wikipedia.org/wiki/Liskov_substitution_principle
 * 
 * RFI 2011-06-22
 */

using static System.Console;

namespace LspPeople;

internal class Program
{
    static void Main()
    {
        // Initialize people list using collection expressions for modern C# syntax
        List<Person> people = new() { new Person { Name = "Adam" }, new Person { Name = "Barry" } };

        foreach (var person in people)
        {
            WriteLine(person.Name);
        }
        WriteLine("-----");

        var charles = new PersonWithAge { Name = "Charles", Age = 25 };
        // Using string interpolation instead of string.Format
        WriteLine($"Name: {charles.Name}\tAge: {charles.Age}");
        WriteLine("-----");

        people.Add(charles);
        foreach (var person in people)
        {
            WriteLine(person.Name); // Every object that is a "Person" or of a type that is a subtype of "Person" has a "Name".
        }
        WriteLine("-----");

        // Using DateOnly and string interpolation
        var dave = new PersonWithDateOfBirth { Name = "Dave", DateOfBirth = new DateOnly(1989, 12, 15) };
        WriteLine($"Name: {dave.Name}\tAge: {dave.Age}");
        WriteLine("-----");

        // Using collection expressions for list initialization
        List<PersonWithAge> peopleWithAges = new() { charles, dave };

        // We can access the age of all these objects correctly despite the different implementations.
        foreach (var personWithAge in peopleWithAges)
        {
            WriteLine($"Name: {personWithAge.Name}\tAge: {personWithAge.Age}");
        }
        WriteLine("-----");

        // However, we will get a run time error if we set the age of these objects.
        foreach (var personWithAge in peopleWithAges)
        {
            //personWithAge.Age++; // This will cause an exception to be thrown!
        }

        // Using collection expressions and DateOnly for initialization
        List<PersonWithAgeV2> peopleWithAgesV2 = new() { 
            new PersonWithAgeFromYearsV2 { Name = "Eddy", YearsOld = 36 }, 
            new PersonWithDateOfBirthV2 { Name = "Frank", DateOfBirth = new DateOnly(1998, 5, 23) } 
        };

        foreach (var personWithAge in peopleWithAgesV2)
        {
            WriteLine($"Name: {personWithAge.Name}\tAge: {personWithAge.Age}");
            //personWithAge.Age++; // This causes a compile time error because we didn't define the "setter" for this property.
        }
    }
}
