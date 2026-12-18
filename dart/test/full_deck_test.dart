import 'package:dart_experiments/full_deck.dart';
import 'package:test/test.dart';

import 'cli_test_utils.dart';

const _script = 'bin/full_deck.dart';

void main() {
  group('CLI', () {
    test('prints all fifty-two cards in source order', () async {
      await expectCliOutput(
        _script,
        [],
        '2D\n2C\n2H\n2S\n'
        '3D\n3C\n3H\n3S\n'
        '4D\n4C\n4H\n4S\n'
        '5D\n5C\n5H\n5S\n'
        '6D\n6C\n6H\n6S\n'
        '7D\n7C\n7H\n7S\n'
        '8D\n8C\n8H\n8S\n'
        '9D\n9C\n9H\n9S\n'
        '0D\n0C\n0H\n0S\n'
        'JD\nJC\nJH\nJS\n'
        'QD\nQC\nQH\nQS\n'
        'KD\nKC\nKH\nKS\n'
        'AD\nAC\nAH\nAS\n',
      );
    });
  });

  group('buildFullDeck', () {
    test('creates fifty-two two-column card entries', () {
      final deck = buildFullDeck();

      expect(deck.length, 52);
      expect(deck.first, ['2', 'D']);
      expect(deck.last, ['A', 'S']);
      expect(deck[8], ['4', 'D']);
    });

    test('preserves rank-major nested-loop order', () {
      final deck = buildFullDeck('AB', 'XY');

      expect(
        deck.map((card) => '${card[0]}${card[1]}').toList(),
        ['AX', 'AY', 'BX', 'BY'],
      );
    });
  });
}
