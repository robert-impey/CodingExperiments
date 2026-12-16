using Spectre.Console.Cli;
using System;
using System.ComponentModel;
using System.Threading;
using static System.Console;

namespace CoinFlipsAreRandom;

class Program
{
    private sealed class Options : CommandSettings
    {
        [CommandOption("-s|--competitionSize <SIZE>")]
        [Description("The size of each coin tossing competition.")]
        public int CompetitionSize { get; set; } = 33551983;

        [CommandOption("-r|--runs <RUNS>")]
        [Description("The number of runs of the competition")]
        public int Runs { get; set; } = 1000;
    }

    private sealed class CoinFlipCommand : Command<Options>
    {
        public override int Execute(CommandContext context, Options settings, CancellationToken cancellationToken)
        {
            WriteLine("heads, tails, flips, heads share");

            var runs = settings.Runs;
            var flips = settings.CompetitionSize;

            var randomNumberGenerator = new Random();

            for (var run = 0; run < runs; run++)
            {
                var heads = 0;

                for (var coinToss = 0; coinToss < flips; coinToss++)
                {
                    var toss = randomNumberGenerator.Next(2);

                    if (toss > 0)
                    {
                        heads++;
                    }
                }

                WriteLine($"{heads}, {flips - heads}, {flips}, {(0.0 + heads) / flips}");
            }

            return 0;
        }
    }

    static int Main(string[] args)
    {
        var app = new CommandApp<CoinFlipCommand>();
        app.Configure(config => config.SetApplicationName("CoinFlipsAreRandom"));
        return app.Run(args);
    }
}
