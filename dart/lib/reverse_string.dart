import 'package:characters/characters.dart';

// Function to reverse a given string using an explicit stack data structure (LIFO).
// This maintains the algorithmic focus of the original experiment.
String reverseStringAlgorithm(String input) {
  // Using List<String> to simulate Stack functionality for pedagogical purposes.
  var graphemeStack = <String>[];

  // 1. Push: Preserve Unicode grapheme clusters instead of splitting surrogate pairs.
  for (var char in input.characters) {
    graphemeStack.add(char);
  }

  // 2. Pop: Build the result string by popping characters off the stack (LIFO).
  StringBuffer reversedString = StringBuffer();
  while (graphemeStack.isNotEmpty) {
    // Simulate 'Pop': Get and remove the last element added.
    var char = graphemeStack.removeLast();
    reversedString.write(char);
  }

  return reversedString.toString();
}