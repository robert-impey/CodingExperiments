import 'dart:io';

import 'package:test/test.dart';

void main() {
  final cases = [
    (
      'matching words',
      ['lemon', 'melon'],
      "Is 'lemon' a permutation of 'melon'? True\n"
    ),
    (
      'different words',
      ['lemon', 'apple'],
      "Is 'lemon' a permutation of 'apple'? False\n"
    ),
    ('no arguments', <String>[], 'Please give me two strings!\n'),
    ('one argument', ['lemon'], 'Please give me two strings!\n'),
    ('too many arguments', ['a', 'b', 'c'], 'Please give me two strings!\n'),
    ('empty strings', ['', ''], "Is '' a permutation of ''? True\n"),
    ('different lengths', ['aa', 'a'], "Is 'aa' a permutation of 'a'? False\n"),
    (
      'repeated characters',
      ['aab', 'abb'],
      "Is 'aab' a permutation of 'abb'? False\n"
    ),
    (
      'case sensitivity',
      ['Ab', 'ba'],
      "Is 'Ab' a permutation of 'ba'? False\n"
    ),
    (
      'UTF-16 code units',
      ['\u{1F600}\u{20000}', '\u{1F400}\u{20200}'],
      "Is '\u{1F600}\u{20000}' a permutation of '\u{1F400}\u{20200}'? True\n",
    ),
  ];

  for (final (name, args, expected) in cases) {
    test(name, () async {
      final result = await Process.run(
        Platform.resolvedExecutable,
        ['bin/is_permutation.dart', ...args],
      );
      expect(result.exitCode, 0);
      expect(result.stdout, expected);
      expect(result.stderr, isEmpty);
    });
  }
}
