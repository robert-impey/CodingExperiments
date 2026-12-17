import 'package:dart_experiments/permutations.dart';
import 'package:test/test.dart';

import 'cli_test_utils.dart';

const _script = 'bin/permutations.dart';

void main() {
  group('CLI', () {
    test('three-pairs command', () async {
      await expectCliOutput(
        _script,
        ['count', 'three-pairs'],
        'Matching Count: 1000\nTotal Count: 1000000\n',
      );
    });

    test('three-unequal-pairs command', () async {
      await expectCliOutput(
        _script,
        ['count', 'three-unequal-pairs'],
        'Matching Count: 720\nTotal Count: 1000000\n',
      );
    });

    test('three-ascending-pairs command', () async {
      await expectCliOutput(
        _script,
        ['count', 'three-ascending-pairs'],
        'Matching Count: 220\nTotal Count: 1000000\n',
      );
    });

    test('three-strictly-ascending-pairs command', () async {
      await expectCliOutput(
        _script,
        ['count', 'three-strictly-ascending-pairs'],
        'Matching Count: 120\nTotal Count: 1000000\n',
      );
    });

    test('no arguments', () async {
      await expectCliOutput(_script, [], 'Tell me what to do!\n');
    });

    test('unknown action', () async {
      await expectCliOutput(_script, ['unknown'], 'Unrecognised action!\n');
    });

    test('case-sensitive action', () async {
      await expectCliOutput(_script, ['Count'], 'Unrecognised action!\n');
    });

    test('missing count', () async {
      await expectCliOutput(
          _script, ['count'], 'What do you want me to count?\n');
    });

    test('unknown count', () async {
      await expectCliOutput(
        _script,
        ['count', 'unknown'],
        'Unrecognised thing to count!\n',
      );
    });

    test('extra arguments are ignored', () async {
      await expectCliOutput(
        _script,
        ['count', 'three-pairs', 'ignored'],
        'Matching Count: 1000\nTotal Count: 1000000\n',
      );
    });
  });

  group('countPermutations', () {
    test('three-pairs library count', () {
      expectPermutationCount(PermutationRule.threePairs, 1000);
    });

    test('three-unequal-pairs library count', () {
      expectPermutationCount(PermutationRule.threeUnequalPairs, 720);
    });

    test('three-ascending-pairs library count', () {
      expectPermutationCount(PermutationRule.threeAscendingPairs, 220);
    });

    test('three-strictly-ascending-pairs library count', () {
      expectPermutationCount(PermutationRule.threeStrictlyAscendingPairs, 120);
    });
  });
}

void expectPermutationCount(PermutationRule rule, int matching) {
  final result = countPermutations(rule);
  expect(result.matching, matching);
  expect(result.total, 1000000);
}
