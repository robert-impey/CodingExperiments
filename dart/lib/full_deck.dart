const fullDeckCards = '234567890JQKA';
const fullDeckSuits = 'DCHS';

List<List<String>> buildFullDeck([
  String cards = fullDeckCards,
  String suits = fullDeckSuits,
]) {
  final cardsCount = cards.length * suits.length;
  final fullDeck = List<List<String>>.generate(
    cardsCount,
    (_) => <String>['', ''],
  );

  var deckPosition = 0;
  for (var i = 0; i < cards.length; i++) {
    for (var j = 0; j < suits.length; j++) {
      fullDeck[deckPosition][0] = cards.substring(i, i + 1);
      fullDeck[deckPosition][1] = suits.substring(j, j + 1);
      deckPosition++;
    }
  }

  return fullDeck;
}
