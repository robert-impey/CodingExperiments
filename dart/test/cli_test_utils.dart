import 'dart:convert';
import 'dart:io';

import 'package:test/test.dart';

Future<void> expectCliOutput(
  String script,
  List<String> args,
  String expected,
) async {
  final result = await Process.run(
    Platform.resolvedExecutable,
    [script, ...args],
    stdoutEncoding: utf8,
  );
  expect(result.exitCode, 0);
  expect((result.stdout as String).replaceAll('\r\n', '\n'), expected);
  expect(result.stderr, isEmpty);
}
