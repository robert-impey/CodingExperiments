import 'package:test/test.dart';
import 'package:dart_experiments/generate_random_ints_file.dart';
import 'dart:io';

import 'cli_test_utils.dart';

const _script = "bin/generate_random_ints_file.dart";

void main() {
  group('CLI', () {
    test("generates a small random integers file", () async {
      await expectCliOutput(
        _script,
        ["-n", "1", "-m", "10", "-r", "10"],
        "",
      );
    });
  });

  group("GenerateRandomIntsFile", () {
    test("uses C sharp option defaults", () {
      final directory =
          Directory.systemTemp.createTempSync('generate-random-int-options-');
      try {
        final options = RandomIntsOptions.fromArguments(
          [],
          defaultDirectory: directory.path,
        );
        expect(options.min, -2147483648);
        expect(options.max, 2147483647);
        expect(options.number, 100000);
        expect(options.directory, directory.path);
      } finally {
        directory.deleteSync(recursive: true);
      }
    });
    test("parses all command line options", () {
      final directory = Directory.systemTemp.path;
      final options = RandomIntsOptions.fromArguments(
        ['-n', '-10', '-m', '10', '-r', '4', '-d', directory],
        defaultDirectory: '/unused',
      );
      expect(options.min, -10);
      expect(options.max, 10);
      expect(options.number, 4);
      expect(options.directory, directory);
    });
    test("rejects a negative number", () {
      expect(
        () => RandomIntsOptions.fromArguments(
          ['--number', '-1'],
          defaultDirectory: Directory.systemTemp.path,
        ),
        throwsFormatException,
      );
    });
    test("generates bounded lines to the requested file", () {
      final directory =
          Directory.systemTemp.createTempSync('generate-random-ints-');
      try {
        final fileName = generateRandomIntsFile(
          min: 1,
          max: 10,
          number: 20,
          directory: directory.path,
          random: Random(12345),
        );
        final lines = File(fileName).readAsLinesSync();
        expect(lines, hasLength(20));
        for (final line in lines) {
          final value = int.parse(line);
          expect(value, greaterThanOrEqualTo(1));
          expect(value, lessThan(10));
        }
      } finally {
        directory.deleteSync(recursive: true);
      }
    });
  });
}
