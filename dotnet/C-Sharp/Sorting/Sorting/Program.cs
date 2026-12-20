using Sorting.Lib;
using Sorting.Lib.Algorithms;
using Spectre.Console;
using Spectre.Console.Cli;
using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Threading;

namespace Sorting;

internal class Program
{
    public sealed class Options : CommandSettings
    {
        [CommandOption("-a|--algorithm <ALGORITHM>")]
        [Description("The sorting algorithm to use.")]
        public string Algorithm { get; set; } = string.Empty;

        [CommandOption("-s|--size <SIZE>")]
        [Description("The size of the array to sort.")]
        public int? Size { get; set; }

        [CommandOption("-r|--range <RANGE>")]
        [Description("The range of integers in the random array.")]
        public int? Range { get; set; }

        [CommandOption("-f|--file <FILE>")]
        [Description("A file containing integers to sort, one per line.")]
        public string FilePath { get; set; }

        [CommandOption("-n|--runs <RUNS>")]
        [Description("The number of runs.")]
        public int Runs { get; set; } = int.MaxValue;

        public override ValidationResult Validate()
        {
            if (string.IsNullOrWhiteSpace(Algorithm))
            {
                return ValidationResult.Error("The sorting algorithm to use is required.");
            }

            if (FilePath is not null && (Size.HasValue || Range.HasValue))
            {
                return ValidationResult.Error("The file option cannot be used with size or range.");
            }

            return ValidationResult.Success();
        }
    }

    public sealed class SortCommand : Command<Options>
    {
        public override int Execute(CommandContext context, Options settings, CancellationToken cancellationToken)
        {
            IIntSorter sorter;
            switch (settings.Algorithm)
            {
                case "bubble":
                    sorter = new BubbleSorter();
                    break;

                case "insertion":
                    sorter = new InsertionSorter();
                    break;

                case "selection":
                    sorter = new SelectionSorter();
                    break;

                case "gnome":
                    sorter = new GnomeSorter();
                    break;

                case "top-down-list-merge":
                    sorter = new TopDownListMergeSorter();
                    break;

                case "heap":
                    sorter = new HeapSorter();
                    break;

                default:
                    Console.WriteLine($"Unrecognised sorter - {settings.Algorithm}!");
                    return 1;
            }

            if (settings.FilePath is not null)
            {
                return SortFile(sorter, settings.FilePath);
            }

            StressTest(sorter, settings.Size ?? 1000, settings.Range ?? 1000, settings.Runs);
            return 0;
        }


    }

    private static int Main(string[] args)
    {
        var app = new CommandApp<SortCommand>();
        app.Configure(config => config.SetApplicationName("Sorting"));
        return app.Run(args);
    }

    private static void StressTest(IIntSorter sorter, int size, int range, int runs)
    {
        var arraysSorted = 0;
        while (arraysSorted < runs)
        {
            var randomArray = new int[size];

            var random = new Random();

            for (var i = 0; i < randomArray.Length; i++)
            {
                randomArray[i] = random.Next(range);
            }

            var sorted = sorter.Sort(randomArray);
            arraysSorted++;

            if (!SortingChecker.IsInOrder(sorted))
            {
                Console.WriteLine("Array not sorted correctly!");
                break;
            }

            if (arraysSorted % 1000 == 0)
            {
                Console.WriteLine($"{arraysSorted} Arrays Sorted");
            }
        }
    }

    private static int SortFile(IIntSorter sorter, string path)
    {
        string[] lines;
        try
        {
            lines = File.ReadAllLines(path);
        }
        catch (IOException exception)
        {
            Console.Error.WriteLine($"Unable to read input file '{path}': {exception.Message}");
            return 1;
        }
        catch (UnauthorizedAccessException exception)
        {
            Console.Error.WriteLine($"Unable to read input file '{path}': {exception.Message}");
            return 1;
        }

        var numbers = new int[lines.Length];
        for (var i = 0; i < lines.Length; i++)
        {
            if (!int.TryParse(lines[i], NumberStyles.Integer, CultureInfo.InvariantCulture, out numbers[i]))
            {
                Console.Error.WriteLine($"Invalid integer on line {i + 1} of '{path}'.");
                return 1;
            }
        }

        var sorted = sorter.Sort(numbers);
        if (!SortingChecker.IsInOrder(sorted))
        {
            Console.Error.WriteLine("Array not sorted correctly!");
            return 1;
        }

        foreach (var number in sorted)
        {
            Console.WriteLine(number);
        }

        return 0;
    }
}
