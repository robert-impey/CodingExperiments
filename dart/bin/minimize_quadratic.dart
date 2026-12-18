import 'package:dart_experiments/minimize_quadratic.dart';

void main() {
  final result = minimizeQuadratic();
  print(
    'Minimum value found at: '
    '(${formatDouble(result.x)}, ${formatDouble(result.value)})',
  );
}
