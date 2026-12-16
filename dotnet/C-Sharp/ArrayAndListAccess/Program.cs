using Spectre.Console;
using Spectre.Console.Cli;
using System.ComponentModel;
using System.Diagnostics;
using static System.Console;

namespace ArrayAndListAccess;

class Program
{
    private sealed class Options : CommandSettings
    {
        [CommandOption("-S|--sizeOfSequence <SIZE>")]
        [Description("The size of the sequence.")]
        public int? SizeOfSequence { get; set; }

        [CommandOption("-A|--numberOfAccesses <ACCESS_COUNT>")]
        [Description("The number of accesses.")]
        public int? NumberOfAccesses { get; set; }

        public override ValidationResult Validate()
        {
            if (!SizeOfSequence.HasValue)
            {
                return ValidationResult.Error("The size of the sequence is required.");
            }

            if (!NumberOfAccesses.HasValue)
            {
                return ValidationResult.Error("The number of accesses is required.");
            }

            return ValidationResult.Success();
        }
    }

    private sealed class AccessCommand : Command<Options>
    {
        public override int Execute(CommandContext context, Options settings, CancellationToken cancellationToken)
        {
            WriteLine($"Experimenting with a sequence of {settings.SizeOfSequence!.Value} numbers.");

            TestEmpty(settings.SizeOfSequence.Value, settings.NumberOfAccesses.Value);
            TestArray(settings.SizeOfSequence.Value, settings.NumberOfAccesses.Value);
            TestList(settings.SizeOfSequence.Value, settings.NumberOfAccesses.Value);
            TestListElementAt(settings.SizeOfSequence.Value, settings.NumberOfAccesses.Value);
            TestLinkedList(settings.SizeOfSequence.Value, settings.NumberOfAccesses.Value);

            return 0;
        }
    }

    static int Main(string[] args)
    {
        var app = new CommandApp<AccessCommand>();
        app.Configure(config => config.SetApplicationName("ArrayAndListAccess"));
        return app.Run(args);
    }

    private static void TestEmpty(int sizeOfSequence, int numberOfAccesses)
    {
        WriteLine("Testing doing nothing");

        var stopwatch = new Stopwatch();

        stopwatch.Start();

        var rand = new Random();

        for (var i = 0; i < numberOfAccesses; i++)
        {
            var index = rand.Next(sizeOfSequence);
        }

        stopwatch.Stop();

        WriteLine($"Nothing accessed in {stopwatch.ElapsedMilliseconds} ms.");
    }

    private static void TestArray(int sizeOfSequence, int numberOfAccesses)
    {
        WriteLine("Testing the array");

        var ary = new int[sizeOfSequence];

        for (var i = 0; i < sizeOfSequence; i++)
        {
            ary[i] = i;
        }

        var stopwatch = new Stopwatch();

        stopwatch.Start();

        var rand = new Random();

        for (var i = 0; i < numberOfAccesses; i++)
        {
            var index = rand.Next(sizeOfSequence);

            var ele = ary[index];
        }

        stopwatch.Stop();

        WriteLine($"Accessed in {stopwatch.ElapsedMilliseconds} ms.");
    }

    private static void TestList(int sizeOfSequence, int numberOfAccesses)
    {
        WriteLine("Testing the list");

        var list = new List<int>();

        for (var i = 0; i < sizeOfSequence; i++)
        {
            list.Add(i);
        }

        var stopwatch = new Stopwatch();

        stopwatch.Start();

        var rand = new Random();

        for (var i = 0; i < numberOfAccesses; i++)
        {
            var index = rand.Next(sizeOfSequence);

            var ele = list[index];
        }

        stopwatch.Stop();

        WriteLine($"Accessed in {stopwatch.ElapsedMilliseconds} ms.");
    }

    private static void TestListElementAt(int sizeOfSequence, int numberOfAccesses)
    {
        WriteLine("Testing the list with element at");

        var list = new List<int>();

        for (var i = 0; i < sizeOfSequence; i++)
        {
            list.Add(i);
        }

        var stopwatch = new Stopwatch();

        stopwatch.Start();

        var rand = new Random();

        for (var i = 0; i < numberOfAccesses; i++)
        {
            var index = rand.Next(sizeOfSequence);

            var ele = list.ElementAt(index);
        }

        stopwatch.Stop();

        WriteLine($"Accessed in {stopwatch.ElapsedMilliseconds} ms.");
    }

    private static void TestLinkedList(int sizeOfSequence, int numberOfAccesses)
    {
        WriteLine("Testing the linked list");

        var list = new LinkedList<int>();

        for (var i = 0; i < sizeOfSequence; i++)
        {
            list.AddLast(i);
        }

        var stopwatch = new Stopwatch();

        stopwatch.Start();

        var rand = new Random();

        for (var i = 0; i < numberOfAccesses; i++)
        {
            var index = rand.Next(sizeOfSequence);

            var ele = list.ElementAt(index);
        }

        stopwatch.Stop();

        WriteLine($"Accessed in {stopwatch.ElapsedMilliseconds} ms.");
    }
}
