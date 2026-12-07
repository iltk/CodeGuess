
using CodeGuess.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeGuess.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        var decks = new List<Deck>
        {
            new Deck
            {
                Name = "C# Basics",
                Questions = new List<Question>
                {
                    MakeQuestion(
                        "Console.WriteLine(\"Hello World\");",
                        "Prints Hello World to the console",
                        "Reads user input",
                        "Creates a new class",
                        "Creates a file"),

                    MakeQuestion(
                        "int x = 10;\nint y = 5;\nConsole.WriteLine(x + y);",
                        "Prints 15",
                        "Prints 105",
                        "Prints 10",
                        "Produces a compilation error"),

                    MakeQuestion(
                        "var numbers = new List<int> { 1, 2, 3 };\nnumbers.Add(4);",
                        "Adds 4 to the list",
                        "Removes 4 from the list",
                        "Creates an array of four strings",
                        "Sorts the list"),

                    MakeQuestion(
                        "for (int i = 0; i < 3; i++)\n{\n    Console.WriteLine(i);\n}",
                        "Prints 0, 1, and 2",
                        "Prints 1, 2, and 3",
                        "Prints 0, 1, 2, and 3",
                        "Prints 3 three times"),

                    MakeQuestion(
                        "string name = \"Alice\";\nConsole.WriteLine(name.ToUpper());",
                        "Prints ALICE",
                        "Prints alice",
                        "Prints Alice",
                        "Changes the string to a number")
                }
            },

            new Deck
            {
                Name = "JavaScript Basics",
                Questions = new List<Question>
                {
                    MakeQuestion(
                        "console.log('Hello World');",
                        "Prints Hello World to the console",
                        "Displays a browser alert",
                        "Creates an HTML element",
                        "Sends an HTTP request"),

                    MakeQuestion(
                        "const numbers = [1, 2, 3];\nnumbers.push(4);",
                        "Adds 4 to the end of the array",
                        "Removes the last element",
                        "Creates a new array without 4",
                        "Sorts the array"),

                    MakeQuestion(
                        "const result = [1, 2, 3].map(x => x * 2);",
                        "Creates an array containing 2, 4, and 6",
                        "Changes the original array to strings",
                        "Removes odd numbers",
                        "Returns the sum of all numbers"),

                    MakeQuestion(
                        "const user = { name: 'Bob', age: 20 };\nconsole.log(user.name);",
                        "Prints Bob",
                        "Prints 20",
                        "Prints undefined",
                        "Deletes the name property"),

                    MakeQuestion(
                        "const result = [1, 2, 3, 4].filter(x => x > 2);",
                        "Returns an array containing 3 and 4",
                        "Returns an array containing 1 and 2",
                        "Returns the number 4",
                        "Multiplies every number by 2")
                }
            },

            new Deck
            {
                Name = "Python Basics",
                Questions = new List<Question>
                {
                    MakeQuestion(
                        "print('Hello World')",
                        "Prints Hello World",
                        "Reads user input",
                        "Creates a variable",
                        "Creates a Python module"),

                    MakeQuestion(
                        "numbers = [1, 2, 3]\nnumbers.append(4)",
                        "Adds 4 to the list",
                        "Removes 4 from the list",
                        "Replaces the first element with 4",
                        "Sorts the list"),

                    MakeQuestion(
                        "for i in range(3):\n    print(i)",
                        "Prints 0, 1, and 2",
                        "Prints 1, 2, and 3",
                        "Prints 0 through 3",
                        "Prints 3 three times"),

                    MakeQuestion(
                        "def square(x):\n    return x * x\n\nprint(square(5))",
                        "Prints 25",
                        "Prints 10",
                        "Prints 5",
                        "Prints 125"),

                    MakeQuestion(
                        "numbers = [1, 2, 3, 4]\nresult = [x for x in numbers if x % 2 == 0]",
                        "Creates a list containing 2 and 4",
                        "Creates a list containing 1 and 3",
                        "Calculates the sum of all numbers",
                        "Removes all numbers from the original list")
                }
            },

            new Deck
            {
                Name = "Java Basics",
                Questions = new List<Question>
                {
                    MakeQuestion(
                        "System.out.println(\"Hello World\");",
                        "Prints Hello World to the console",
                        "Creates a new object",
                        "Reads user input",
                        "Creates a Java package"),

                    MakeQuestion(
                        "int x = 10;\nint y = 5;\nSystem.out.println(x * y);",
                        "Prints 50",
                        "Prints 15",
                        "Prints 105",
                        "Prints 2"),

                    MakeQuestion(
                        "String name = \"Alice\";\nSystem.out.println(name.length());",
                        "Prints 5",
                        "Prints Alice",
                        "Prints 6",
                        "Prints 0"),

                    MakeQuestion(
                        "int[] numbers = {1, 2, 3};\nSystem.out.println(numbers[0]);",
                        "Prints 1",
                        "Prints 0",
                        "Prints 3",
                        "Prints 2"),

                    MakeQuestion(
                        "for (int i = 1; i <= 3; i++) {\n    System.out.println(i);\n}",
                        "Prints 1, 2, and 3",
                        "Prints 0, 1, and 2",
                        "Prints 1, 2, 3, and 4",
                        "Prints 3 three times")
                }
            },

            new Deck
            {
                Name = "SQL Basics",
                Questions = new List<Question>
                {
                    MakeQuestion(
                        "SELECT * FROM Products;",
                        "Retrieves all columns and rows from Products",
                        "Deletes all products",
                        "Creates a new Products table",
                        "Updates all product prices"),

                    MakeQuestion(
                        "SELECT Name FROM Products WHERE Price > 100;",
                        "Retrieves names of products costing more than 100",
                        "Retrieves products costing less than 100",
                        "Increases all product prices by 100",
                        "Deletes products costing more than 100"),

                    MakeQuestion(
                        "INSERT INTO Products (Name, Price)\nVALUES ('Mouse', 25);",
                        "Inserts a new product named Mouse",
                        "Updates an existing product",
                        "Deletes a product named Mouse",
                        "Creates a new database"),

                    MakeQuestion(
                        "UPDATE Products SET Price = 50 WHERE Id = 1;",
                        "Sets the price of product 1 to 50",
                        "Creates a new product with ID 1",
                        "Deletes product 1",
                        "Changes every product's ID to 50"),

                    MakeQuestion(
                        "SELECT COUNT(*) FROM Products;",
                        "Returns the number of rows in Products",
                        "Returns the total of all prices",
                        "Returns the highest product price",
                        "Returns all product names")
                }
            }
        };

        foreach (var deck in decks)
        {
            // Prevent duplicate decks when restarting the API
            if (!await db.Decks.AnyAsync(d => d.Name == deck.Name))
            {
                db.Decks.Add(deck);
            }
        }

        await db.SaveChangesAsync();
    }

    private static Question MakeQuestion(
        string code,
        string correct,
        string wrong1,
        string wrong2,
        string wrong3)
    {
        return new Question
        {
            Code = code,
            AnswerOptions = new List<AnswerOption>
            {
                new AnswerOption { Text = correct, IsCorrect = true },
                new AnswerOption { Text = wrong1, IsCorrect = false },
                new AnswerOption { Text = wrong2, IsCorrect = false },
                new AnswerOption { Text = wrong3, IsCorrect = false }
            }
        };
    }
}
