using Spectre.Console.Cli;
using System;
using System.ComponentModel;
using System.IO;
using System.Threading;

namespace GenerateRandomIntsFile
{
    class Program
    {
        private sealed class Options : CommandSettings
        {
            [CommandOption("-m|--max <MAX>")]
            [Description("The max random number.")]
            public int Max { get; set; } = int.MaxValue;

            [CommandOption("-n|--min <MIN>")]
            [Description("The min random number.")]
            public int Min { get; set; } = int.MinValue;

            [CommandOption("-r|--number <NUMBER>")]
            [Description("The number of numbers to generate.")]
            public int Number { get; set; } = 100000;

            [CommandOption("-d|--directory <DIRECTORY>")]
            [Description("The directory in which to save the file.")]
            public string Directory { get; set; } = Path.GetTempPath();
        }

        private sealed class GenerateCommand : Command<Options>
        {
            public override int Execute(CommandContext context, Options settings, CancellationToken cancellationToken)
            {
                var fileName = Path.Combine(settings.Directory, $"rand_{settings.Min}_{settings.Max}_{settings.Number}.txt");

                using (var outputFile = new StreamWriter(fileName))
                {
                    var prng = new Random();
                    for (var i = 0; i < settings.Number; i++)
                    {
                        outputFile.WriteLine(prng.Next(settings.Min, settings.Max));
                    }
                }

                return 0;
            }
        }

        static int Main(string[] args)
        {
            var app = new CommandApp<GenerateCommand>();
            app.Configure(config => config.SetApplicationName("GenerateRandomIntsFile"));
            return app.Run(args);
        }
    }
}
