using Xunit;

namespace Sorting.Test
{
    public class FileOptionValidationTest
    {
        [Fact]
        public void FileOption_IsValidWithoutRandomInputOptions()
        {
            var settings = new Sorting.Program.Options
            {
                Algorithm = "heap",
                FilePath = "input.txt"
            };

            Assert.True(settings.Validate().Successful);
        }

        [Theory]
        [InlineData(true, false)]
        [InlineData(false, true)]
        public void FileOption_CannotBeCombinedWithRandomInputOptions(
            bool includeSize,
            bool includeRange)
        {
            var settings = new Sorting.Program.Options
            {
                Algorithm = "heap",
                FilePath = "input.txt",
                Size = includeSize ? 10 : null,
                Range = includeRange ? 10 : null
            };

            var validation = settings.Validate();

            Assert.False(validation.Successful);
            Assert.Equal(
                "The file option cannot be used with size or range.",
                validation.Message);
        }
    }
}
