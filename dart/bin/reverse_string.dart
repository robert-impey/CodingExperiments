import 'package:dart_experiments/reverse_string.dart';

void main(List<String> args) {
  if (args.isEmpty) {
    print("Give me a string to work with!");
    return;
  }

  // Process each command-line argument through the algorithmic function.
  for (var arg in args) {
    final reversedString = reverseStringAlgorithm(arg);
    print(reversedString);
  }
}
