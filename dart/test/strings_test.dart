import 'dart:io';

import 'package:test/test.dart';
import 'package:dart_experiments/strings.dart';

import 'cli_test_utils.dart';

const _script = "bin/strings.dart";

void main() {
  group('CLI', () {
    test("prints prompt when no subcommand is provided", () async {
      await expectCliOutput(
        _script,
        [],
        "Tell me what to do!\n",
      );
    });
    test("list prints empty output for missing file", () async {
      await expectCliOutput(
        _script,
        ["list", "nonexistent_strings_test_file.txt"],
        "",
      );
    });
    test("count_lengths prints empty output for missing file", () async {
      await expectCliOutput(
        _script,
        ["count_lengths", "nonexistent_strings_test_file.txt"],
        "",
      );
    });
    test("list prints whitespace-delimited tokens from file", () async {
      final directory =
          Directory.systemTemp.createTempSync('strings-cli-list-');
      try {
        final file =
            File('${directory.path}${Platform.pathSeparator}sample.txt');
        file.writeAsStringSync(
            'alpha  beta\ngamma\ta\nbb   alpha\n   c   delta\n');
        await expectCliOutput(
          _script,
          ['list', file.path],
          'alpha\nbeta\ngamma\na\nbb\nalpha\nc\ndelta\n',
        );
      } finally {
        directory.deleteSync(recursive: true);
      }
    });
    test("count_lengths prints ascending byte-length counts from file",
        () async {
      final directory = Directory.systemTemp.createTempSync('strings-cli-cnt-');
      try {
        final file =
            File('${directory.path}${Platform.pathSeparator}sample.txt');
        file.writeAsStringSync(
            'alpha  beta\ngamma\ta\nbb   alpha\n   c   delta\n');
        await expectCliOutput(
          _script,
          ['count_lengths', file.path],
          '1 2\n2 1\n4 1\n5 4\n',
        );
      } finally {
        directory.deleteSync(recursive: true);
      }
    });
  });

  group("Strings", () {
    test("readTokens splits on ASCII whitespace", () {
      final directory = Directory.systemTemp.createTempSync('strings-lib-');
      try {
        final file =
            File('${directory.path}${Platform.pathSeparator}sample.txt');
        file.writeAsStringSync(
            'alpha  beta\ngamma\ta\nbb   alpha\n   c   delta\n');
        expect(
          readTokens(file.path),
          ['alpha', 'beta', 'gamma', 'a', 'bb', 'alpha', 'c', 'delta'],
        );
      } finally {
        directory.deleteSync(recursive: true);
      }
    });
    test("readTokens returns empty list for missing file", () {
      final missingPath =
          '${Directory.systemTemp.path}${Platform.pathSeparator}strings_missing_${DateTime.now().microsecondsSinceEpoch}.txt';
      expect(readTokens(missingPath), isEmpty);
    });
    test("countTokenLengths returns ascending byte-length counts", () {
      final directory = Directory.systemTemp.createTempSync('strings-count-');
      try {
        final file =
            File('${directory.path}${Platform.pathSeparator}sample.txt');
        file.writeAsStringSync(
            'alpha  beta\ngamma\ta\nbb   alpha\n   c   delta\n');
        final counts = countTokenLengths(file.path);
        expect(counts.keys.toList(), [1, 2, 4, 5]);
        expect(counts.values.toList(), [2, 1, 1, 4]);
      } finally {
        directory.deleteSync(recursive: true);
      }
    });
    test("countTokenLengths counts UTF-8 byte lengths", () {
      final directory = Directory.systemTemp.createTempSync('strings-utf8-');
      try {
        final file = File('${directory.path}${Platform.pathSeparator}utf8.txt');
        file.writeAsStringSync('é a\n');
        final counts = countTokenLengths(file.path);
        expect(counts.keys.toList(), [1, 2]);
        expect(counts.values.toList(), [1, 1]);
      } finally {
        directory.deleteSync(recursive: true);
      }
    });
    test("countTokenLengths returns empty map for missing file", () {
      final missingPath =
          '${Directory.systemTemp.path}${Platform.pathSeparator}strings_missing_${DateTime.now().microsecondsSinceEpoch}.txt';
      expect(countTokenLengths(missingPath), isEmpty);
    });
    test("readTokenBytes and countTokenLengths handle non-UTF-8 bytes", () {
      final directory = Directory.systemTemp.createTempSync('strings-latin1-');
      try {
        final file =
            File('${directory.path}${Platform.pathSeparator}latin1.txt');
        // "café a\n" encoded as Latin-1 (0xe9 is invalid standalone UTF-8 byte)
        file.writeAsBytesSync([0x63, 0x61, 0x66, 0xe9, 0x20, 0x61, 0x0a]);
        final tokens = readTokenBytes(file.path);
        expect(tokens, hasLength(2));
        expect(tokens[0], [0x63, 0x61, 0x66, 0xe9]);
        expect(tokens[1], [0x61]);
        final counts = countTokenLengths(file.path);
        expect(counts.keys.toList(), [1, 4]);
        expect(counts.values.toList(), [1, 1]);
      } finally {
        directory.deleteSync(recursive: true);
      }
    });
  });
}
