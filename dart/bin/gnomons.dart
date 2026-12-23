import 'dart:io';
import 'package:args/args.dart';

const int defaultMax = 5;

class GnomonsOptions {
  final int max;

  const GnomonsOptions({
    this.max = defaultMax,
  });

  static ArgParser createParser() {
    return ArgParser()
      ..addOption(
        'max',
        abbr: 'm',
        defaultsTo: defaultMax.toString(),
        help: 'The max number.',
      )
      ..addFlag(
        'help',
        abbr: 'h',
        negatable: false,
        help: 'Prints this usage information.',
      );
  }

  factory GnomonsOptions.fromArguments(List<String> arguments) {
    final parser = createParser();
    final results = parser.parse(arguments);

    final max = int.tryParse(results['max'] as String);

    if (max == null) {
      throw FormatException('Invalid integer for --max');
    }

    return GnomonsOptions(
      max: max,
    );
  }
}

void print_gnomon(int size) {
  for (var i = 0; i < size; i++) {
    stdout.write("a");
  }
  stdout.writeln();

  for (var i = 0; i < size - 1; i++) {
    for (var j = 0; j < size - 1; j++) {
      stdout.write(" ");
    }
    stdout.write("a");
    stdout.writeln();
  }
}

void gnomons({
  int max = defaultMax,
}) {
  for (var n = 1; n <= max; n++) {
    stdout.write(n);
    stdout.writeln();

    print_gnomon(n);

    stdout.writeln();
  }
}

void main(List<String> arguments) {
  try {
    final parser = GnomonsOptions.createParser();
    final results = parser.parse(arguments);
    if (results['help'] as bool) {
      stdout.writeln(parser.usage);
      return;
    }

    final options = GnomonsOptions.fromArguments(
      arguments,
    );
    gnomons(
      max: options.max,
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
