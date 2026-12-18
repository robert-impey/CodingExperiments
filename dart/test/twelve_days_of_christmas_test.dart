import 'package:dart_experiments/twelve_days_of_christmas.dart';
import 'package:test/test.dart';

import 'cli_test_utils.dart';

const _script = 'bin/twelve_days_of_christmas.dart';

void main() {
  group('CLI', () {
    test('prints the total number of gifts', () async {
      await expectCliOutput(
        _script,
        [],
        'The total number of gifts: 364\n',
      );
    });
  });

  group('calculateTotalGifts', () {
    test('calculates gifts across twelve days', () {
      expect(calculateTotalGifts(), 364);
    });
  });
}
