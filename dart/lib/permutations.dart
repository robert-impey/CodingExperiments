enum PermutationRule {
  threePairs,
  threeUnequalPairs,
  threeAscendingPairs,
  threeStrictlyAscendingPairs,
}

({int matching, int total}) countPermutations(PermutationRule rule) {
  var total = 0;
  var matching = 0;

  for (var i = 0; i <= 9; i++) {
    for (var ii = 0; ii <= 9; ii++) {
      for (var j = 0; j <= 9; j++) {
        for (var jj = 0; jj <= 9; jj++) {
          for (var k = 0; k <= 9; k++) {
            for (var kk = 0; kk <= 9; kk++) {
              total++;
              if (i == ii && j == jj && k == kk && _matches(rule, i, j, k)) {
                matching++;
              }
            }
          }
        }
      }
    }
  }

  return (matching: matching, total: total);
}

bool _matches(PermutationRule rule, int i, int j, int k) {
  return switch (rule) {
    PermutationRule.threePairs => true,
    PermutationRule.threeUnequalPairs => i != j && i != k && j != k,
    PermutationRule.threeAscendingPairs => i <= j && j <= k,
    PermutationRule.threeStrictlyAscendingPairs => i < j && j < k,
  };
}
