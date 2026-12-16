using Spectre.Console.Cli;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using static System.Console;

namespace FindEquilibriumIndex;

public static class Program
{
    private sealed class Options : CommandSettings
    {
        [CommandOption("-f|--file <FILENAME>")]
        [Description("The file containing the integers")]
        public string FileName { get; set; } = string.Empty;
    }

    private sealed class FindCommand : AsyncCommand<Options>
    {
        public override async Task<int> ExecuteAsync(CommandContext context, Options settings, CancellationToken cancellationToken)
        {
            await PrintEquilibriumIndex(settings.FileName);
            return 0;
        }
    }

    public static async Task<int> Main(string[] args)
    {
        var app = new CommandApp<FindCommand>();
        app.Configure(config => config.SetApplicationName("FindEquilibriumIndex"));
        return await app.RunAsync(args);
    }

    private static async Task PrintEquilibriumIndex(string fileName)
    {
        var numbers = ReadFile(fileName);

        var a = await numbers.ToArrayAsync();

        var equilibriumIndex = FindEquilibriumIndex(a, a.Length);

        WriteLine(equilibriumIndex);
    }

    private static int FindEquilibriumIndex(int[] a, int n)
    {
        long sum = 0;

        for (var i = 0; i < n; i++)
        {
            sum += a[i];
        }

        long left = 0;
        long right = sum;

        for (var i = 0; i < n; i++)
        {
            right -= a[i];

            if (left == right)
            {
                return i;
            }

            left += a[i];
        }

        return -1;
    }

    private static async IAsyncEnumerable<int> ReadFile(string fileName)
    {
        foreach (var line in await File.ReadAllLinesAsync(fileName))
        {
            if (int.TryParse(line, out int n))
            {
                yield return n;
            }
        }
    }
}
