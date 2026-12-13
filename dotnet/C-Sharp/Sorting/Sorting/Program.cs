using Sorting.Lib;
using Sorting.Lib.Algorithms;
using Spectre.Console;
using Spectre.Console.Cli;
using System;
using System.ComponentModel;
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
        public int Size { get; set; } = 1000;

        [CommandOption("-r|--range <RANGE>")]
        [Description("The range of integers in the random array.")]
        public int Range { get; set; } = 1000;

        [CommandOption("-n|--runs <RUNS>")]
        [Description("The number of runs.")]
        public int Runs { get; set; } = int.MaxValue;

        public override ValidationResult Validate()
        {
            return string.IsNullOrWhiteSpace(Algorithm)
                ? ValidationResult.Error("The sorting algorithm to use is required.")
                : ValidationResult.Success();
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

            StressTest(sorter, settings.Size, settings.Range, settings.Runs);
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
}
