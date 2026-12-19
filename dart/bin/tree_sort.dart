import 'package:dart_experiments/tree_sort.dart';

void main(List<String> args) {
  final unsorted = [9, 3, 4, 7, 8, 2, 1, 6, 5];
  final sorted = TreeSorter().sort(unsorted);

  print(sorted.join(' '));
}
