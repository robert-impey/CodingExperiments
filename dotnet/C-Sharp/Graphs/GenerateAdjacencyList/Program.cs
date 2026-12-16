using Graphs;
using Spectre.Console.Cli;
using System.ComponentModel;
using System.Threading;

namespace GenerateAdjacencyList
{
    class Program
    {
        private sealed class Options : CommandSettings
        {
            [CommandOption("-s|--size <SIZE>")]
            [Description("The size of the graph")]
            public int Size { get; set; } = 5;

            [CommandOption("-t|--threshold <THRESHOLD>")]
            [Description("The threshold for an edge")]
            public double Threshold { get; set; } = 0.3;

            [CommandOption("-b|--bidi")]
            [Description("Edges are considered bidirectional")]
            public bool Bidirectional { get; set; }
        }

        private sealed class GenerateCommand : Command<Options>
        {
            public override int Execute(CommandContext context, Options settings, CancellationToken cancellationToken)
            {
                var graph = GraphGenerator.Generate(settings.Size, settings.Threshold);

                if (settings.Bidirectional)
                {
                    DotPrinter.PrintBidirectional(graph);
                }
                else
                {
                    DotPrinter.Print(graph);
                }

                return 0;
            }
        }

        static int Main(string[] args)
        {
            var app = new CommandApp<GenerateCommand>();
            app.Configure(config => config.SetApplicationName("GenerateAdjacencyList"));
            return app.Run(args);
        }
    }
}
