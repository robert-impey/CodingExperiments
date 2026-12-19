import 'package:test/test.dart';
import 'package:dart_experiments/tree_sort.dart';

import 'cli_test_utils.dart';

const _script = 'bin/tree_sort.dart';

void main() {
  group('CLI', () {
    test('fixed tree-sort example', () async {
      await expectCliOutput(
        _script,
        [],
        '1 2 3 4 5 6 7 8 9\n',
      );
    });
  });

  group('TreeSorter', () {
    final treeSorter = TreeSorter();

    test('sorts empty array', () {
      expect(treeSorter.sort([]), isEmpty);
    });

    test('sorts singleton array', () {
      expect(treeSorter.sort([1]), [1]);
    });

    test('sorts unsorted array', () {
      expect(
        treeSorter.sort([9, 3, 4, 7, 8, 2, 1, 6, 5]),
        [1, 2, 3, 4, 5, 6, 7, 8, 9],
      );
    });

    test('sorts array with duplicates', () {
      expect(
        treeSorter.sort([9, 3, 4, 3, 7, 8, 2, 1, 1, 6, 9, 5]),
        [1, 1, 2, 3, 3, 4, 5, 6, 7, 8, 9, 9],
      );
    });

    test('sorts all-identical array', () {
      expect(treeSorter.sort([5, 5, 5, 5]), [5, 5, 5, 5]);
    });

    test('sorts pre-sorted array', () {
      expect(treeSorter.sort([1, 2, 3, 4, 5]), [1, 2, 3, 4, 5]);
    });

    test('sorts reverse-sorted array', () {
      expect(treeSorter.sort([9, 8, 7, 6, 5]), [5, 6, 7, 8, 9]);
    });

    test('sorts large array with frequent duplicates', () {
      final input = List<int>.filled(10000, 1);
      for (var i = 0; i < 5; i++) {
        input[i] = 100 - i;
      }
      final expected = List<int>.from(input)..sort();

      expect(treeSorter.sort(input), expected);
    });

    test('sorts negative numbers', () {
      expect(treeSorter.sort([-3, -1, 0, 2, -4]), [-4, -3, -1, 0, 2]);
    });

    test('sorts mixed signs including zero', () {
      expect(treeSorter.sort([-5, 0, 3, -2, 7]), [-5, -2, 0, 3, 7]);
    });

    test('sorts extreme integers', () {
      const minimum = -9223372036854775808;
      const maximum = 9223372036854775807;
      expect(treeSorter.sort([maximum, minimum, 42]), [minimum, 42, maximum]);
    });

    test('rejects null input', () {
      expect(() => treeSorter.sort(null), throwsArgumentError);
    });

    test('sorts singleton with duplicate root value', () {
      expect(treeSorter.sort([7, 7]), [7, 7]);
    });

    test('does not mutate the input', () {
      final input = [9, 3, 4, 7, 8, 2, 1, 6, 5];
      final original = List<int>.from(input);

      treeSorter.sort(input);

      expect(input, original);
    });
  });
}
