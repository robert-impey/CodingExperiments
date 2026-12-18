int calculateTotalGifts() {
  var totalGifts = 0;

  for (var dayOfChristmas = 1; dayOfChristmas <= 12; dayOfChristmas++) {
    for (var gifts = 1; gifts <= dayOfChristmas; gifts++) {
      totalGifts += gifts;
    }
  }

  return totalGifts;
}
