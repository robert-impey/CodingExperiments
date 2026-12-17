import 'dart:io';

import 'package:dart_experiments/permutations.dart';
import 'package:test/test.dart';

void main() {
  final counts = [
    (PermutationRule.threePairs, 'three-pairs', 1000),
    (PermutationRule.threeUnequalPairs, 'three-unequal-pairs', 720),
    (PermutationRule.threeAscendingPairs, 'three-ascending-pairs', 220),
    (
      PermutationRule.threeStrictlyAscendingPairs,
      'three-strictly-ascending-pairs',
      120,
    ),
  ];

  for (final (rule, argument, matching) in counts) {
    test('$argument library count', () {
      final result = countPermutations(rule);
      expect(result.matching, matching);
      expect(result.total, 1000000);
    });

    test('$argument command', () async {
      final result = await Process.run(
        Platform.resolvedExecutable,
        ['bin/permutations.dart', 'count', argument],
      );
      expect(result.exitCode, 0);
      expect(
          result.stdout, 'Matching Count: $matching\nTotal Count: 1000000\n');
      expect(result.stderr, isEmpty);
    });
  }

  final invalidCases = [
    (<String>[], 'Tell me what to do!\n'),
    (['unknown'], 'Unrecognised action!\n'),
    (['Count'], 'Unrecognised action!\n'),
    (['count'], 'What do you want me to count?\n'),
    (['count', 'unknown'], 'Unrecognised thing to count!\n'),
  ];
  for (final (args, expected) in invalidCases) {
    test('command arguments $args', () async {
      final result = await Process.run(
        Platform.resolvedExecutable,
        ['bin/permutations.dart', ...args],
      );
      expect(result.exitCode, 0);
      expect(result.stdout, expected);
      expect(result.stderr, isEmpty);
    });
  }

  test('extra arguments are ignored', () async {
    final result = await Process.run(
      Platform.resolvedExecutable,
      ['bin/permutations.dart', 'count', 'three-pairs', 'ignored'],
    );
    expect(result.exitCode, 0);
    expect(result.stdout, 'Matching Count: 1000\nTotal Count: 1000000\n');
    expect(result.stderr, isEmpty);
  });
}
