import 'package:dart_experiments/permutations.dart';

void main(List<String> args) {
  if (args.isEmpty) {
    print('Tell me what to do!');
    return;
  }
  if (args[0] != 'count') {
    print('Unrecognised action!');
    return;
  }
  if (args.length < 2) {
    print('What do you want me to count?');
    return;
  }

  final rule = switch (args[1]) {
    'three-pairs' => PermutationRule.threePairs,
    'three-unequal-pairs' => PermutationRule.threeUnequalPairs,
    'three-ascending-pairs' => PermutationRule.threeAscendingPairs,
    'three-strictly-ascending-pairs' =>
      PermutationRule.threeStrictlyAscendingPairs,
    _ => null,
  };
  if (rule == null) {
    print('Unrecognised thing to count!');
    return;
  }

  final result = countPermutations(rule);
  print('Matching Count: ${result.matching}');
  print('Total Count: ${result.total}');
}
