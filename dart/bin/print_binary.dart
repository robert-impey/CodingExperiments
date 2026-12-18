import 'package:dart_experiments/print_binary.dart';

void main(List<String> args) {
  for (final arg in args) {
    final n = tryParseInt32(arg);
    if (n != null) {
      print(printBinaryAlgorithm(n));
    }
  }
}
