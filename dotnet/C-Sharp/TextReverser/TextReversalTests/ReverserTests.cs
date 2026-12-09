using Xunit;
using static TextReversal.Reverser;

namespace TextReversalTests
{
    public class ReverserTests
    {
        [Fact]
        public void TestZeroLengthString()
        {
            var input = string.Empty;

            var output = Reverse(input);

            Assert.Equal(string.Empty, output);
        }

        [Fact]
        public void TestReversalIsReflexive()
        {
            var input = "apple";

            var output = Reverse(Reverse(input));

            Assert.Equal(input, output);
        }

        [Fact]
        public void TestReverses()
        {
            var input = "apple";

            var output = Reverse(input);

            Assert.Equal("elppa", output);
        }
    }
}
