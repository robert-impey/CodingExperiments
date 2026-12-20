using System.Collections.Generic;

namespace Sorting.Lib.Algorithms
{
    public class Tree
    {
        public int Value { get; }
        public Tree Left { get; set; }
        public Tree Right { get; set; }

        public Tree(int value)
        {
            Value = value;
        }

        public void Add(int other)
        {
            if (Value > other)
            {
                if (Left == null)
                {
                    Left = new Tree(other);
                }
                else
                {
                    Left.Add(other);
                }
            }
            else if (Right == null)
            {
                Right = new Tree(other);
            }
            else
            {
                Right.Add(other);
            }
        }

        public List<int> Traverse()
        {
            var collectedValues = new List<int>();
            var stack = new Stack<Tree>();
            Tree current = this;

            while (current != null || stack.Count > 0)
            {
                while (current != null)
                {
                    stack.Push(current);
                    current = current.Left;
                }

                current = stack.Pop();
                collectedValues.Add(current.Value);
                current = current.Right;
            }

            return collectedValues;
        }
    }
}
