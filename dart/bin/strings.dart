import 'dart:io';

import 'package:dart_experiments/strings.dart';

void main(List<String> arguments) {
  final parser = createStringsParser();
  try {
    final results = parser.parse(arguments);
    final command = results.command;

    if (command == null) {
      if (results['help'] as bool) {
        stdout.write(formatTopLevelUsage(parser));
        return;
      }
      stdout.writeln('Tell me what to do!');
      return;
    }

    if (command.name == 'list') {
      final subParser = parser.commands['list']!;
      if (command['help'] as bool) {
        stdout.writeln(
          formatSubcommandUsage('list', 'List contents of a file', subParser),
        );
        return;
      }
      if (command.rest.isEmpty) {
        stderr.writeln('file is required');
        exitCode = 64;
        return;
      }
      if (command.rest.length > 1) {
        stderr.writeln(
          'The following argument was not expected: ${command.rest[1]}',
        );
        exitCode = 64;
        return;
      }
      final tokens = readTokenBytes(command.rest.single);
      for (final token in tokens) {
        stdout.add(token);
        stdout.add(const [0x0A]);
      }
      return;
    }

    if (command.name == 'count_lengths') {
      final subParser = parser.commands['count_lengths']!;
      if (command['help'] as bool) {
        stdout.writeln(
          formatSubcommandUsage(
            'count_lengths',
            'Count the lengths of the lines',
            subParser,
          ),
        );
        return;
      }
      if (command.rest.isEmpty) {
        stderr.writeln('file is required');
        exitCode = 64;
        return;
      }
      if (command.rest.length > 1) {
        stderr.writeln(
          'The following argument was not expected: ${command.rest[1]}',
        );
        exitCode = 64;
        return;
      }
      final counts = countTokenLengths(command.rest.single);
      for (final entry in counts.entries) {
        stdout.writeln('${entry.key} ${entry.value}');
      }
      return;
    }

    stdout.writeln('Tell me what to do!');
  } on FormatException catch (error) {
    stderr.writeln(error.message);
    exitCode = 64;
  }
}
