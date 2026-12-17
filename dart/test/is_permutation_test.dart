import 'package:test/test.dart';

import '../bin/is_permutation.dart' as app;
import 'cli_test_utils.dart';

const _script = 'bin/is_permutation.dart';

void main() {
  group('CLI', () {
    test('matching words', () async {
      await expectCliOutput(
        _script,
        ['lemon', 'melon'],
        "Is 'lemon' a permutation of 'melon'? True\n",
      );
    });

    test('different words', () async {
      await expectCliOutput(
        _script,
        ['lemon', 'apple'],
        "Is 'lemon' a permutation of 'apple'? False\n",
      );
    });

    test('no arguments', () async {
      await expectCliOutput(_script, [], 'Please give me two strings!\n');
    });

    test('one argument', () async {
      await expectCliOutput(
          _script, ['lemon'], 'Please give me two strings!\n');
    });

    test('too many arguments', () async {
      await expectCliOutput(
        _script,
        ['a', 'b', 'c'],
        'Please give me two strings!\n',
      );
    });

    test('empty strings', () async {
      await expectCliOutput(
          _script, ['', ''], "Is '' a permutation of ''? True\n");
    });

    test('different lengths', () async {
      await expectCliOutput(
        _script,
        ['aa', 'a'],
        "Is 'aa' a permutation of 'a'? False\n",
      );
    });

    test('repeated characters', () async {
      await expectCliOutput(
        _script,
        ['aab', 'abb'],
        "Is 'aab' a permutation of 'abb'? False\n",
      );
    });

    test('case sensitivity', () async {
      await expectCliOutput(
        _script,
        ['Ab', 'ba'],
        "Is 'Ab' a permutation of 'ba'? False\n",
      );
    });

    test('UTF-16 code units', () async {
      await expectCliOutput(
        _script,
        ['\u{1F600}\u{20000}', '\u{1F400}\u{20200}'],
        "Is '\u{1F600}\u{20000}' a permutation of '\u{1F400}\u{20200}'? True\n",
      );
    });
  });

  group('isPermutation', () {
    test('matching words', () {
      expect(app.isPermutation('lemon', 'melon'), isTrue);
    });

    test('different words', () {
      expect(app.isPermutation('lemon', 'apple'), isFalse);
    });

    test('empty strings', () {
      expect(app.isPermutation('', ''), isTrue);
    });

    test('different lengths', () {
      expect(app.isPermutation('aa', 'a'), isFalse);
    });

    test('repeated characters', () {
      expect(app.isPermutation('aab', 'abb'), isFalse);
    });

    test('case sensitivity', () {
      expect(app.isPermutation('Ab', 'ba'), isFalse);
    });

    test('UTF-16 code units', () {
      expect(
        app.isPermutation('\u{1F600}\u{20000}', '\u{1F400}\u{20200}'),
        isTrue,
      );
    });
  });
}
