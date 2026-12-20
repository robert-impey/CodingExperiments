using System;
using Sorting.Lib;
using Sorting.Lib.Algorithms;
using Shouldly;
using Xunit;

namespace Sorting.Test
{
    public class IntegerInputParserTest
    {
        [Fact]
        public void ParseLines_ParsesIntegersAndPreservesInputOrder()
        {
            var numbers = IntegerInputParser.ParseLines(new[] { " 4 ", "-2", "0", "4" });

            numbers.ShouldBe(new[] { 4, -2, 0, 4 });
            new HeapSorter().Sort(numbers).ShouldBe(new[] { -2, 0, 4, 4 });
        }

        [Fact]
        public void ParseLines_ReportsInvalidLineNumber()
        {
            var exception = Should.Throw<FormatException>(
                () => IntegerInputParser.ParseLines(new[] { "1", "not-an-integer" }));

            exception.Message.ShouldBe("Invalid integer on line 2");
        }

        [Fact]
        public void ParseLines_ReturnsEmptyArrayForEmptyInput()
        {
            IntegerInputParser.ParseLines(Array.Empty<string>()).ShouldBeEmpty();
        }
    }
}
