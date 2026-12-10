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
                Name = "Languages",
                Questions = new List<Question>
                {
                    // HolyC
                    MakeQuestion(
                        """
                        U0 Main()
                        {
                            I64 x = 21;
                            "%d\n", x * 2;
                        }
                        Main;
                        """,
                        "Prints 42",
                        "Contacts a divine entity",
                        "Boots the TempleOS kernel",
                        "Compilation error: missing printf"),

                    // https://esolangs.org/wiki/Chicken
                    MakeQuestion(
                        string.Join("\n",
                            string.Join(" ", Enumerable.Repeat("chicken", 22)),
                            string.Join(" ", Enumerable.Repeat("chicken", 17)),
                            "chicken chicken",
                            ""),
                        "Outputs 19",
                        "Outputs 39",
                        "Outputs chicken",
                        "Simulates a poultry farm")
                }
            },

            new Deck
            {
                Name = "Obfuscated Code",
                Questions = new List<Question>
                {
                    // https://en.wikipedia.org/wiki/Malbolge
                    MakeQuestion(
                        """
                        (=<`#9]~6ZY327Uv4-QsqpMn&+Ij"'E%e{Ab~w=_:]Kw%o44Uqp0/Q?xNvL:`H%c#DD2^WV>gY;dts76qKJImZkj
                        """,
                        "Prints Hello, World!",
                        "Calculates a SHA-256 hash",
                        "Decrypts classified documents",
                        "Boots a virtual machine"),

                    // Eight-instruction esoteric language
                    MakeQuestion(
                        "+++++++++[>++++++++<-]>.+.",
                        "Prints HI",
                        "Prints 72 and 73",
                        "Prints 9",
                        "Allocates 72 GB of memory"),

                    // https://esolangs.org/wiki/Befunge
                    MakeQuestion(
                        "987**1-.@",
                        "Prints 503",
                        "Prints 985",
                        "Prints 504",
                        "Generates a random password"),

                    // Obfuscated JavaScript
                    MakeQuestion(
                        """
                        console.log(
                            (![]+[])[+[]]+(!![]+[])[+[]]
                        );
                        """,
                        "Prints ft",
                        "Prints false true",
                        "Prints 01",
                        "Prints NaN"),

                    // C
                    MakeQuestion(
                        """
                        #include <stdio.h>

                        int main(void)
                        {
                            printf("%c%c", 1["?H"], 1["?I"]);
                        }
                        """,
                        "Prints HI",
                        "Prints ??",
                        "Compilation error",
                        "Prints memory addresses")
                }
            },

            new Deck
            {
                Name = "JavaScript",
                Questions = new List<Question>
                {
                    MakeQuestion(
                        "console.log([] == ![]);",
                        "true",
                        "false",
                        "undefined",
                        "TypeError"),

                    MakeQuestion(
                        """
                        console.log("b" + "a" + +"a" + "a");
                        """,
                        "baNaNa",
                        "baaa",
                        "NaN",
                        "banana"),

                    MakeQuestion(
                        """
                        console.log(["1", "2", "3"].map(parseInt));
                        """,
                        "[1, NaN, NaN]",
                        "[1, 2, 3]",
                        "[NaN, NaN, NaN]",
                        "[1, 1, 1]"),

                    MakeQuestion(
                        "console.log(0.1 + 0.2 === 0.3);",
                        "false",
                        "true",
                        "undefined",
                        "JavaScript has achieved consciousness"),

                    MakeQuestion(
                        "console.log(typeof NaN, typeof null);",
                        "number object",
                        "NaN null",
                        "undefined object",
                        "number null")
                }
            },

            new Deck
            {
                Name = "Obscure Languages",
                Questions = new List<Question>
                {
                    // https://esolangs.org/wiki/Deadfish
                    MakeQuestion(
                        "iissso",
                        "Outputs 0",
                        "Outputs 256",
                        "Outputs 16",
                        "Terminates with a stack overflow"),

                    // Forth
                    MakeQuestion(
                        "3 4 + 2 * .",
                        "Prints 14",
                        "Prints 11",
                        "Prints 9",
                        "Prints 34"),

                    // https://aplwiki.com/wiki/Index_Generator
                    MakeQuestion(
                        """
                        ⎕IO←1
                        +/⍳5
                        """,
                        "Evaluates to 15",
                        "Evaluates to 10",
                        "Evaluates to 5",
                        "Starts a distributed database"),

                    // Prolog
                    MakeQuestion(
                        """
                        parent(alice, bob).
                        parent(bob, charlie).

                        grandparent(X, Z) :-
                            parent(X, Y),
                            parent(Y, Z).

                        ?- grandparent(alice, Who).
                        """,
                        "Who = charlie",
                        "Who = bob",
                        "Who = alice",
                        "false"),

                    // COBOL (free source format)
                    MakeQuestion(
                        """
                        IDENTIFICATION DIVISION.
                        PROGRAM-ID. DEMO.
                        PROCEDURE DIVISION.
                            DISPLAY "HELLO".
                            STOP RUN.
                        """,
                        "Prints HELLO",
                        "Starts an IBM mainframe",
                        "Prints DEMO",
                        "Stops the operating system")
                }
            },

            new Deck
            {
                Name = "Unusual GitHub Projects",
                Questions = new List<Question>
                {
                    // https://github.com/samuelmarina/is-even
                    MakeQuestion(
                        """
                        const isEven = require('@samuelmarina/is-even');

                        console.log(isEven(2));
                        """,
                        "Prints true",
                        "Prints false",
                        "Prints 2",
                        "Requires a PhD in mathematics"),

                    // https://github.com/mtoyoda/sl
                    MakeQuestion(
                        """
                        $ sl
                        """,
                        "Displays an animated steam locomotive",
                        "Lists files in reverse order",
                        "Puts the computer to sleep",
                        "Starts a Linux server"),

                    // https://github.com/kelseyhightower/nocode
                    MakeQuestion(
                        """
                        // No executable code.



                        """,
                        "Does absolutely nothing",
                        "Implements a serverless architecture",
                        "Runs a background worker",
                        "Creates an invisible user interface"),

                    // https://github.com/piuccio/cowsay
                    MakeQuestion(
                        """
                        const cowsay = require("cowsay");

                        console.log(cowsay.say({
                            text: "Your code is in production."
                        }));
                        """,
                        "Displays a cow saying Your code is in production.",
                        "Deploys the application to production",
                        "Converts JavaScript into machine code",
                        "Notifies the development team by email"),

                    // https://github.com/EnterpriseQualityCoding/FizzBuzzEnterpriseEdition
                    // Illustrative pseudocode inspired by the project
                    MakeQuestion(
                        """
                        IFizzBuzzServiceFactory factory =
                            new FizzBuzzServiceFactory();

                        IFizzBuzzService service =
                            factory.Create();

                        IFizzBuzzResult result =
                            service.Execute(15);

                        result.Display();
                        """,
                        "The intended output is FizzBuzz",
                        "Processes a financial transaction",
                        "Initializes a distributed banking system",
                        "Deploys a Kubernetes cluster")
                }
            },

            new Deck
            {
                Name = "Overengineered Solutions",
                Questions = new List<Question>
                {
                    MakeQuestion(
                        """
                        var x = Enumerable.Range(1, 100)
                            .Where(n => n % 2 == 0)
                            .Select(n => n * 0 + 1)
                            .Aggregate(0, (a, b) => a + b);

                        Console.WriteLine(x);
                        """,
                        "Prints 50",
                        "Prints 100",
                        "Prints 0",
                        "Prints 2550"),

                    MakeQuestion(
                        """
                        var value = System.Text.Json.JsonSerializer
                            .Deserialize<int>(
                                System.Text.Json.JsonSerializer
                                    .Serialize(42));

                        Console.WriteLine(value);
                        """,
                        "Prints 42",
                        "Prints \"42\" with quotation marks",
                        "Prints null",
                        "Creates a new database"),

                    MakeQuestion(
                        """
                        var type = typeof(string);

                        var property = type.GetProperty("Length")!;

                        Console.WriteLine(
                            property.GetValue("Hello"));
                        """,
                        "Prints 5",
                        "Prints System.String",
                        "Prints Hello",
                        "Prints 0"),

                    MakeQuestion(
                        """
                        var task = Task.Run(() => 1);

                        var result = await task
                            .ContinueWith(t => t.Result + 1);

                        Console.WriteLine(result);
                        """,
                        "Prints 2",
                        "Prints 1",
                        "Prints the thread ID",
                        "Always causes a deadlock"),

                    MakeQuestion(
                        """
                        var x = System.Numerics.BigInteger
                            .Pow(2, 100);

                        var y = System.Numerics.BigInteger
                            .Pow(2, 99);

                        Console.WriteLine(x / y);
                        """,
                        "Prints 2",
                        "Prints 1",
                        "Prints 100",
                        "Throws an integer overflow exception")
                }
            },

            new Deck
            {
                Name = "Mixed Languages - Advanced",
                Questions = new List<Question>
                {
                    // Python
                    MakeQuestion(
                        """
                        print((lambda f: f(f))(
                            lambda f: lambda n:
                                1 if n == 0
                                else n * f(f)(n - 1)
                        )(5))
                        """,
                        "Prints 120",
                        "Prints 25",
                        "Prints 15",
                        "Raises RecursionError"),

                    // C#
                    MakeQuestion(
                        """
                        int x = 0;

                        Console.WriteLine(x++ + ++x);
                        """,
                        "Prints 2",
                        "Prints 1",
                        "Prints 3",
                        "Produces a compilation error"),

                    // SQL
                    MakeQuestion(
                        """
                        WITH RECURSIVE t(n) AS (
                            SELECT 1
                            UNION ALL
                            SELECT n * 2
                            FROM t
                            WHERE n < 16
                        )
                        SELECT SUM(n) FROM t;
                        """,
                        "Returns 31",
                        "Returns 16",
                        "Returns 32",
                        "Runs forever"),

                    // Java
                    MakeQuestion(
                        """
                        System.out.println(
                            Integer.toBinaryString(-1).length()
                        );
                        """,
                        "Prints 32",
                        "Prints 1",
                        "Prints 64",
                        "Prints 2"),

                    // JavaScript
                    MakeQuestion(
                        """
                        console.log((function f(n) {
                            return n ? n ^ f(n - 1) : 0;
                        })(7));
                        """,
                        "Prints 0",
                        "Prints 7",
                        "Prints 28",
                        "Prints 1")
                }
            }
        };

        foreach (var deck in decks)
        {
            // Prevent duplicate decks when restarting the API.
            if (!await db.Decks.AnyAsync(d => d.Name == deck.Name))
            {
                // games ask for questions by position 0, 1, 2...
                int position = 0;
                foreach (var question in deck.Questions)
                    question.Position = position++;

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
                new AnswerOption
                {
                    Text = correct,
                    IsCorrect = true
                },
                new AnswerOption
                {
                    Text = wrong1,
                    IsCorrect = false
                },
                new AnswerOption
                {
                    Text = wrong2,
                    IsCorrect = false
                },
                new AnswerOption
                {
                    Text = wrong3,
                    IsCorrect = false
                }
            }
            .OrderBy(_ => Random.Shared.Next())   // shuffle, so the right answer isn't always A
            .ToList()
        };
    }
}
