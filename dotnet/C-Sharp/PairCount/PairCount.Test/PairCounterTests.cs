using System;
using Xunit;
using PairCount.Lib;

namespace PairCount.Test
{
    public class PairCounterTests
    {
        [Fact]
        public void EmptyArray()
        {
            Assert.Equal(0, PairCounter.Count(0, new int[0]));
        }

        [Fact]
        public void SingleElementArray()
        {
            int[] a = { 1 };
            Assert.Equal(1, PairCounter.Count(2, a));
        }

        [Fact]
        public void SingleElementArrayNoPairs()
        {
            int[] a = { 1 };
            Assert.Equal(0, PairCounter.Count(1, a));
        }

        [Fact]
        public void TwoDifferentElements()
        {
            int[] a = { 1, 2 };
            Assert.Equal(2, PairCounter.Count(3, a));
        }

        [Fact]
        public void TwoDifferentElementsNoPairs()
        {
            int[] a = { 1, 2 };
            Assert.Equal(0, PairCounter.Count(0, a));
        }

        [Fact]
        public void TwoSameNumber()
        {
            int[] a = { 1, 1 };
            Assert.Equal(4, PairCounter.Count(2, a));
        }

        [Fact]
        public void TwoSameNumberNoPairs()
        {
            int[] a = { 1, 1 };
            Assert.Equal(0, PairCounter.Count(1, a));
        }

        [Fact]
        public void MixedPairs()
        {
            int[] a = { 1, 2, 3 };
            Assert.Equal(3, PairCounter.Count(4, a));
        }

        [Fact]
        public void MixedPairsWithRepeats()
        {
            int[] a = { 1, 2, 2, 3 };
            Assert.Equal(6, PairCounter.Count(4, a));
        }

        [Fact]
        public void Negatives()
        {
            int[] a = { -1 };
            Assert.Equal(1, PairCounter.Count(-2, a));
        }
    }
}
