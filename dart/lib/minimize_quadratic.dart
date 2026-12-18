({double x, double value}) minimizeQuadratic({
  double min = 0.0,
  double max = 10.0,
  double step = 0.001,
}) {
  var bestX = min;
  var bestCandidate = f(min);

  for (var x = min + step; x <= max; x += step) {
    final candidate = f(x);
    if (candidate < bestCandidate) {
      bestX = x;
      bestCandidate = candidate;
    }
  }

  return (x: bestX, value: bestCandidate);
}

double f(double x) => (x * x) - (2.0 * x) + 1.0;

String formatDouble(double value) {
  if (value == value.roundToDouble()) {
    return value.toStringAsFixed(0);
  }
  return value.toString();
}
