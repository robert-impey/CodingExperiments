import 'package:dart_experiments/print_binary.dart';
import 'package:test/test.dart';

import 'cli_test_utils.dart';

const _script = 'bin/print_binary.dart';

void main() {
  group('CLI', () {
    test('prints signed integer boundaries', () async {
      await expectCliOutput(
        _script,
        ['1', '-1', '2147483647', '-2147483648'],
        '00000000000000000000000000000001\n'
        '11111111111111111111111111111111\n'
        '01111111111111111111111111111111\n'
        '10000000000000000000000000000000\n',
      );
    });

    test('ignores invalid and overflowing arguments', () async {
      await expectCliOutput(
        _script,
        ['abc', '2147483648', '-2147483649', '0', '8', '3.5'],
        '00000000000000000000000000000000\n'
        '00000000000000000000000000001000\n',
      );
    });

    test('with no arguments produces no output', () async {
      await expectCliOutput(_script, [], '');
    });

    test('accepts whitespace and explicit signs', () async {
      await expectCliOutput(
        _script,
        [' 42 ', '+7', '-0'],
        '00000000000000000000000000101010\n'
        '00000000000000000000000000000111\n'
        '00000000000000000000000000000000\n',
      );
    });
  });

  group('printBinaryAlgorithm', () {
    test('accepts signed integer boundaries', () {
      expect(tryParseInt32('2147483647'), 2147483647);
      expect(tryParseInt32('-2147483648'), -2147483648);
    });

    test('rejects overflow and invalid text', () {
      expect(tryParseInt32('2147483648'), isNull);
      expect(tryParseInt32('-2147483649'), isNull);
      expect(tryParseInt32('abc'), isNull);
    });

    test('prints one', () {
      expect(
        printBinaryAlgorithm(1),
        '00000000000000000000000000000001',
      );
    });

    test('prints minus one', () {
      expect(
        printBinaryAlgorithm(-1),
        '11111111111111111111111111111111',
      );
    });

    test('prints minimum integer', () {
      expect(
        printBinaryAlgorithm(-2147483648),
        '10000000000000000000000000000000',
      );
    });
  });
}
