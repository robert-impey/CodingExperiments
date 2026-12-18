import 'package:test/test.dart';
import 'package:dart_experiments/reverse_string.dart';

import 'cli_test_utils.dart';

const _script = 'bin/reverse_string.dart';

void main() {
  group('CLI', () {
    test('simple word', () async {
      await expectCliOutput(_script, ['hello'], 'olleh\n');
    });

    test('phrase with spaces', () async {
      await expectCliOutput(_script, ['race car'], 'rac ecar\n');
    });

    test('no arguments', () async {
      await expectCliOutput(
        _script,
        [],
        'Give me a string to work with!\n',
      );
    });

    test('empty string', () async {
      await expectCliOutput(_script, [''], '\n');
    });

    test('complex Unicode characters', () async {
      await expectCliOutput(_script, ['🔥✨🌍'], '🌍✨🔥\n');
    });

    test('multiple arguments', () async {
      await expectCliOutput(
        _script,
        ['hello', 'world'],
        'olleh\ndlrow\n',
      );
    });
  });

  group('reverseStringAlgorithm', () {
    test('simple word', () {
      expect(reverseStringAlgorithm('hello'), 'olleh');
    });

    test('phrase with spaces', () {
      expect(reverseStringAlgorithm('race car'), 'rac ecar');
    });

    test('empty string', () {
      expect(reverseStringAlgorithm(''), '');
    });

    test('complex Unicode characters', () {
      expect(reverseStringAlgorithm('🔥✨🌍'), '🌍✨🔥');
    });

    test('single character', () {
      expect(reverseStringAlgorithm('a'), 'a');
    });
  });
}
