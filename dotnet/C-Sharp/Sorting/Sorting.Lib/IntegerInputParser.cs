using System;
using System.Collections.Generic;
using System.Globalization;

namespace Sorting.Lib
{
    public static class IntegerInputParser
    {
        public static int[] ParseLines(IEnumerable<string> lines)
        {
            ArgumentNullException.ThrowIfNull(lines);

            var numbers = new List<int>();
            var lineNumber = 0;
            foreach (var line in lines)
            {
                lineNumber++;
                if (!int.TryParse(line, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number))
                {
                    throw new FormatException($"Invalid integer on line {lineNumber}");
                }

                numbers.Add(number);
            }

            return numbers.ToArray();
        }
    }
}
