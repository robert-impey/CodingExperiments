import 'dart:io';
import 'dart:math';
import 'package:args/args.dart';
export 'dart:math' show Random;

const int defaultMin = -2147483648;
const int defaultMax = 2147483647;
const int defaultNumber = 100000;

class RandomIntsOptions {
  final int min;
  final int max;
  final int number;
  final String directory;

  const RandomIntsOptions({
    this.min = defaultMin,
    this.max = defaultMax,
    this.number = defaultNumber,
    required this.directory,
  });

  static ArgParser createParser({required String defaultDirectory}) {
    return ArgParser()
      ..addOption(
        'min',
        abbr: 'n',
        defaultsTo: defaultMin.toString(),
        help: 'The min random number.',
      )
      ..addOption(
        'max',
        abbr: 'm',
        defaultsTo: defaultMax.toString(),
        help: 'The max random number.',
      )
      ..addOption(
        'number',
        abbr: 'r',
        defaultsTo: defaultNumber.toString(),
        help: 'The number of numbers to generate.',
      )
      ..addOption(
        'directory',
        abbr: 'd',
        defaultsTo: defaultDirectory,
        help: 'The directory in which to save the file.',
      )
      ..addFlag(
        'help',
        abbr: 'h',
        negatable: false,
        help: 'Prints this usage information.',
      );
  }

  factory RandomIntsOptions.fromArguments(
    List<String> arguments, {
    required String defaultDirectory,
  }) {
    final parser = createParser(defaultDirectory: defaultDirectory);
    final results = parser.parse(arguments);

    final min = int.tryParse(results['min'] as String);
    final max = int.tryParse(results['max'] as String);
    final number = int.tryParse(results['number'] as String);

    if (min == null) {
      throw FormatException('Invalid integer for --min');
    }
    if (max == null) {
      throw FormatException('Invalid integer for --max');
    }
    if (number == null) {
      throw FormatException('Invalid integer for --number');
    }
    if (number < 0) {
      throw FormatException('--number must not be negative');
    }

    return RandomIntsOptions(
      min: min,
      max: max,
      number: number,
      directory: results['directory'] as String,
    );
  }
}

String generateRandomIntsFile({
  int min = defaultMin,
  int max = defaultMax,
  int number = defaultNumber,
  required String directory,
  Random? random,
}) {
  final range = max - min;
  if (range <= 0) {
    throw ArgumentError('Max must be greater than min');
  }

  final outputDirectory = Directory(directory);
  final fileName = '${outputDirectory.path}${Platform.pathSeparator}'
      'rand_${min}_${max}_${number}.txt';
  final outputFile = File(fileName);

  final generator = random ?? Random();
  final output = StringBuffer();
  for (var i = 0; i < number; i++) {
    output.writeln(min + generator.nextInt(range));
  }
  outputFile.writeAsStringSync(output.toString());

  return fileName;
}
