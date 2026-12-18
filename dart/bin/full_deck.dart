import 'package:dart_experiments/full_deck.dart';

void main() {
  final fullDeck = buildFullDeck();

  for (var i = 0; i < fullDeck.length; i++) {
    print('${fullDeck[i][0]}${fullDeck[i][1]}');
  }
}
