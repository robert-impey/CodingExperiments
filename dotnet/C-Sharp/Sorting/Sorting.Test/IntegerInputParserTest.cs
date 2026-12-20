using Sorting.Lib;
using Sorting.Lib.Algorithms;
using Xunit;

namespace Sorting.Test
{
    public class IntegerInputParserTest
    {
        [Fact]
        public void ParseLines_ParsesIntegersAndPreservesInputOrder()
        {
            var numbers = IntegerInputParser.ParseLines(new[] { " 4 ", "-2", "0", "4" });

            Assert.Equal(new[] { 4, -2, 0, 4 }, numbers);
            Assert.Equal(new[] { -2, 0, 4, 4 }, new HeapSorter().Sort(numbers));
        }

        [Fact]
        public void ParseLines_ReportsInvalidLineNumber()
        {
            var exception = Assert.Throws<System.FormatException>(
                () => IntegerInputParser.ParseLines(new[] { "1", "not-an-integer" }));

            Assert.Equal("Invalid integer on line 2", exception.Message);
        }

        [Fact]
        public void ParseLines_ReturnsEmptyArrayForEmptyInput()
        {
            Assert.Empty(IntegerInputParser.ParseLines(System.Array.Empty<string>()));
        }
    }
}
