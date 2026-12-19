import 'dart:io';
import 'dart:math';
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

  factory RandomIntsOptions.fromArguments(
    List<String> arguments, {
    required String defaultDirectory,
  }) {
    var min = defaultMin;
    var max = defaultMax;
    var number = defaultNumber;
    var directory = defaultDirectory;

    for (var i = 0; i < arguments.length; i++) {
      final argument = arguments[i];

      String readValue(String option) {
        if (i + 1 >= arguments.length) {
          throw FormatException('Missing value for $option');
        }
        return arguments[++i];
      }

      switch (argument) {
        case '-n':
        case '--min':
          min = int.parse(readValue(argument));
        case '-m':
        case '--max':
          max = int.parse(readValue(argument));
        case '-r':
        case '--number':
          number = int.parse(readValue(argument));
        case '-d':
        case '--directory':
          directory = readValue(argument);
        default:
          throw FormatException('Unknown argument: $argument');
      }
    }

    return RandomIntsOptions(
      min: min,
      max: max,
      number: number,
      directory: directory,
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
