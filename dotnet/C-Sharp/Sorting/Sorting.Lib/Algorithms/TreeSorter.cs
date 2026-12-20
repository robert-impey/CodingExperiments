using System;
using Sorting.Lib;

namespace Sorting.Lib.Algorithms
{
    public class TreeSorter : IIntSorter
    {
        public int[] Sort(int[] items)
        {
            if (items == null)
            {
                throw new ArgumentNullException(nameof(items), "Input must not be null");
            }

            if (items.Length < 2)
            {
                return (int[])items.Clone();
            }

            var tree = new Tree(items[0]);
            for (var i = 1; i < items.Length; i++)
            {
                tree.Add(items[i]);
            }

            return tree.Traverse().ToArray();
        }
    }
}
