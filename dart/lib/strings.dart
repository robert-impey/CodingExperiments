import 'dart:collection';
import 'dart:convert';
import 'dart:io';
import 'dart:typed_data';

import 'package:args/args.dart';

bool _isAsciiWhitespace(int byte) {
  return byte == 0x20 || // space
      byte == 0x09 || // horizontal tab
      byte == 0x0A || // newline
      byte == 0x0B || // vertical tab
      byte == 0x0C || // form feed
      byte == 0x0D; // carriage return
}

/// Reads whitespace-delimited raw byte tokens from [filePath], matching C++ `ifstream >> s`.
/// Returns an empty list if the file does not exist or cannot be opened.
List<Uint8List> readTokenBytes(String filePath) {
  final file = File(filePath);
  RandomAccessFile raf;
  try {
    raf = file.openSync(mode: FileMode.read);
  } on FileSystemException {
    return <Uint8List>[];
  }

  final tokens = <Uint8List>[];
  final current = BytesBuilder(copy: false);
  final chunk = Uint8List(65536);

  try {
    while (true) {
      final bytesRead = raf.readIntoSync(chunk);
      if (bytesRead == 0) {
        break;
      }
      for (var i = 0; i < bytesRead; i++) {
        final byte = chunk[i];
        if (_isAsciiWhitespace(byte)) {
          if (current.isNotEmpty) {
            tokens.add(current.takeBytes());
          }
        } else {
          current.addByte(byte);
        }
      }
    }
    if (current.isNotEmpty) {
      tokens.add(current.takeBytes());
    }
  } on FileSystemException {
    return tokens;
  } finally {
    raf.closeSync();
  }
  return tokens;
}

String _decodeToken(Uint8List bytes) {
  try {
    return utf8.decode(bytes);
  } on FormatException {
    return latin1.decode(bytes);
  }
}

/// Reads whitespace-delimited tokens from [filePath], matching C++ `ifstream >> s`.
/// Returns an empty list if the file does not exist or cannot be opened.
List<String> readTokens(String filePath) {
  return readTokenBytes(filePath).map(_decodeToken).toList();
}

/// Counts token byte lengths using an ordered tree map, matching C++ `std::map<size_t, int>`.
SplayTreeMap<int, int> countTokenLengths(String filePath) {
  final counts = SplayTreeMap<int, int>();
  final tokens = readTokenBytes(filePath);
  for (final token in tokens) {
    final length = token.length;
    if (counts.containsKey(length)) {
      counts[length] = counts[length]! + 1;
    } else {
      counts[length] = 1;
    }
  }
  return counts;
}

ArgParser createStringsParser() {
  final listParser = ArgParser()
    ..addFlag(
      'help',
      abbr: 'h',
      negatable: false,
      help: 'Print this help message and exit',
    );
  final countLengthsParser = ArgParser()
    ..addFlag(
      'help',
      abbr: 'h',
      negatable: false,
      help: 'Print this help message and exit',
    );

  return ArgParser()
    ..addFlag(
      'help',
      abbr: 'h',
      negatable: false,
      help: 'Print this help message and exit',
    )
    ..addCommand('list', listParser)
    ..addCommand('count_lengths', countLengthsParser);
}

String formatTopLevelUsage(ArgParser parser) {
  final buffer = StringBuffer()
    ..writeln('My CLI Tool')
    ..writeln()
    ..writeln('Usage: strings [OPTIONS] [SUBCOMMAND]')
    ..writeln()
    ..writeln('OPTIONS:')
    ..writeln(parser.usage)
    ..writeln()
    ..writeln('SUBCOMMANDS:')
    ..writeln('  list                        List contents of a file')
    ..writeln('  count_lengths               Count the lengths of the lines');
  return buffer.toString();
}

String formatSubcommandUsage(
    String name, String description, ArgParser parser) {
  final buffer = StringBuffer()
    ..writeln(description)
    ..writeln()
    ..writeln('Usage: strings $name [OPTIONS] file')
    ..writeln()
    ..writeln('POSITIONALS:')
    ..writeln('  file TEXT REQUIRED          File to list')
    ..writeln()
    ..writeln('OPTIONS:')
    ..write(parser.usage);
  return buffer.toString();
}
