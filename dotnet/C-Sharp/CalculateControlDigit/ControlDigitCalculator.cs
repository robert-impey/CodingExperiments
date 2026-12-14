using System;
using System.Collections.Generic;
using System.Linq;

namespace CalculateControlDigit
{
    internal static class ControlDigitCalculator
    {
        internal static (int?, string) ParseAndCalculate(string input)
        {
            int inputNumber;
            if (int.TryParse(input, out inputNumber))
            {
                return CheckAndCalculate(inputNumber);
            }
            else
            {
                return (null, "Unable to parse the input!");
            }
        }

        private static (int?, string) CheckAndCalculate(int inputNumber)
        {
            if (inputNumber < 0)
            {
                return (null, "The input number must be positive!");
            }

            var result = Calculate(inputNumber);

            return (result, "");
        }

        private static int Calculate(int inputNumber)
        {
            var digits = GetDigits(inputNumber);
            var factors = GetFactors().GetEnumerator();
            var weightedDigits = GetWeightedDigits(digits, factors);

            var sum = weightedDigits.Sum();

            var result = sum % 11;

            if (result == 10)
            {
                result = 1;
            }

            return result;
        }

        private static IEnumerable<int> GetWeightedDigits(IEnumerable<int> digits, IEnumerator<int> factors)
        {
            foreach (var digit in digits)
            {
                factors.MoveNext();
                yield return digit * factors.Current;
            }
        }

        private static IEnumerable<int> GetDigits(int number)
        {
            var digits = new List<int>();

            do
            {
                var digit = number % 10;

                digits.Add(digit);

                number /= 10;
            } while (number > 0);
            return digits;
        }

        private static IEnumerable<int> GetFactors()
        {
            for (var i = 0; true; i++)
            {
                yield return i % 2 == 0 ? 3 : 1;
            }
        }
    }
}
