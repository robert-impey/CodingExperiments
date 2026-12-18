int? tryParseInt32(String arg) {
  final trimmed = arg.trim();
  final value = int.tryParse(trimmed);
  if (value == null || value < -2147483648 || value > 2147483647) {
    return null;
  }
  return value;
}

String printBinaryAlgorithm(int n) {
  var numBits = 32;
  var checkBit = 0x80000000;
  n &= 0xffffffff;

  final result = StringBuffer();
  for (var i = 0; i < numBits; i++) {
    if ((checkBit & n) == 0) {
      result.write('0');
    } else {
      result.write('1');
    }
    n = (n << 1) & 0xffffffff;
  }
  return result.toString();
}
