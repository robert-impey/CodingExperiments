using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using Xunit;

namespace Sorting.Test
{
    public class FileOptionTest
    {
        [Fact]
        public async Task FileOption_SortsIntegersAndWritesOnePerLine()
        {
            var inputPath = CreateInputFile("4", "-2", "0");

            try
            {
                var result = await RunProgramAsync("-a", "heap", "-f", inputPath);

                Assert.Equal(0, result.ExitCode);
                Assert.Equal(
                    $"-2{Environment.NewLine}0{Environment.NewLine}4{Environment.NewLine}",
                    result.StandardOutput);
            }
            finally
            {
                File.Delete(inputPath);
            }
        }

        [Fact]
        public async Task FileOption_InvalidInteger_ReturnsError()
        {
            var inputPath = CreateInputFile("1", "not-an-integer");

            try
            {
                var result = await RunProgramAsync("-a", "heap", "--file", inputPath);

                Assert.Equal(1, result.ExitCode);
                Assert.Contains("Invalid integer on line 2", result.StandardError);
            }
            finally
            {
                File.Delete(inputPath);
            }
        }

        [Fact]
        public async Task FileOption_MissingFile_ReturnsError()
        {
            var missingPath = Path.Combine(Path.GetTempPath(), $"sorting-missing-{Guid.NewGuid():N}.txt");

            var result = await RunProgramAsync("-a", "heap", "-f", missingPath);

            Assert.Equal(1, result.ExitCode);
            Assert.Contains("Unable to read input file", result.StandardError);
        }

        [Theory]
        [InlineData("--size")]
        [InlineData("--range")]
        public async Task FileOption_CannotBeCombinedWithRandomInputOption(string conflictingOption)
        {
            var result = await RunProgramAsync(
                "-a",
                "heap",
                "--file",
                "input.txt",
                conflictingOption,
                "10");

            Assert.NotEqual(0, result.ExitCode);
            Assert.Contains(
                "The file option cannot be used with size or range.",
                result.StandardError + result.StandardOutput);
        }

        private static string CreateInputFile(params string[] lines)
        {
            var path = Path.Combine(Path.GetTempPath(), $"sorting-input-{Guid.NewGuid():N}.txt");
            File.WriteAllLines(path, lines);
            return path;
        }

        private static async Task<ProcessResult> RunProgramAsync(params string[] arguments)
        {
            var startInfo = new ProcessStartInfo("dotnet")
            {
                RedirectStandardError = true,
                RedirectStandardOutput = true,
                UseShellExecute = false
            };
            startInfo.ArgumentList.Add(GetSortingAssemblyPath());

            foreach (var argument in arguments)
            {
                startInfo.ArgumentList.Add(argument);
            }

            using var process = Process.Start(startInfo)
                ?? throw new InvalidOperationException("Unable to start the Sorting program.");
            var standardOutput = process.StandardOutput.ReadToEndAsync();
            var standardError = process.StandardError.ReadToEndAsync();
            await process.WaitForExitAsync();

            return new ProcessResult(
                process.ExitCode,
                await standardOutput,
                await standardError);
        }

        private static string GetSortingAssemblyPath()
        {
            var testOutputDirectory = new DirectoryInfo(
                Path.TrimEndingDirectorySeparator(AppContext.BaseDirectory));
            var configuration = testOutputDirectory.Parent?.Name ?? "Debug";
            var targetFramework = testOutputDirectory.Name;
            var projectDirectory = Path.GetFullPath(
                Path.Combine(AppContext.BaseDirectory, "../../../../Sorting"));

            return Path.Combine(
                projectDirectory,
                "bin",
                configuration,
                targetFramework,
                "Sorting.dll");
        }

        private sealed record ProcessResult(int ExitCode, string StandardOutput, string StandardError);
    }
}
