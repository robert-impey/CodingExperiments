import 'package:dart_experiments/minimize_quadratic.dart';
import 'package:test/test.dart';

import 'cli_test_utils.dart';

const _script = 'bin/minimize_quadratic.dart';

void main() {
  group('CLI', () {
    test('prints the minimum found', () async {
      await expectCliOutput(
        _script,
        [],
        'Minimum value found at: (1.0000000000000007, 0)\n',
      );
    });
  });

  group('minimizeQuadratic', () {
    test('calculates the quadratic minimum', () {
      final result = minimizeQuadratic();

      expect(result.x, 1.0000000000000007);
      expect(result.value, 0);
    });

    test('evaluates the quadratic function', () {
      expect(f(0), 1);
      expect(f(1), 0);
      expect(f(2), 1);
    });

    test('formats whole values like C sharp output', () {
      expect(formatDouble(0), '0');
      expect(formatDouble(1.0), '1');
      expect(formatDouble(1.0000000000000007), '1.0000000000000007');
    });
  });
}
