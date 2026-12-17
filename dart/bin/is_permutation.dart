void main(List<String> args) {
  if (args.length != 2) {
    print('Please give me two strings!');
    return;
  }

  final first = args[0];
  final second = args[1];
  final result = isPermutation(first, second) ? 'True' : 'False';
  print("Is '$first' a permutation of '$second'? $result");
}

bool isPermutation(String first, String second) {
  if (first.length != second.length) {
    return false;
  }

  // C# compares UTF-16 code units, not Unicode scalar values.
  final firstUnits = first.codeUnits.toList()..sort();
  final secondUnits = second.codeUnits.toList()..sort();
  for (var i = 0; i < firstUnits.length; i++) {
    if (firstUnits[i] != secondUnits[i]) {
      return false;
    }
  }
  return true;
}
