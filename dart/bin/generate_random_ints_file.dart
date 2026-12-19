import 'dart:io';

import 'package:dart_experiments/generate_random_ints_file.dart';

void main(List<String> arguments) {
  try {
    final defaultDirectory = Directory.systemTemp.path;
    final parser = RandomIntsOptions.createParser(
      defaultDirectory: defaultDirectory,
    );
    final results = parser.parse(arguments);
    if (results['help'] as bool) {
      stdout.writeln(parser.usage);
      return;
    }

    final options = RandomIntsOptions.fromArguments(
      arguments,
      defaultDirectory: defaultDirectory,
    );
    generateRandomIntsFile(
      min: options.min,
      max: options.max,
      number: options.number,
      directory: options.directory,
    );
  } on FormatException catch (error) {
    stderr.writeln(error.message);
    exitCode = 64;
  } on ArgumentError catch (error) {
    stderr.writeln(error.message);
    exitCode = 64;
  } on FileSystemException catch (error) {
    stderr.writeln(error.message);
    exitCode = 1;
  }
}
