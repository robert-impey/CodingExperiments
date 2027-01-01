package com.robertimpey.springbootexp.stringdecoratordemo;

import org.junit.jupiter.api.Test;

import static org.junit.jupiter.api.Assertions.assertEquals;

class StringDecoratorsTest {
    @Test
    void simpleStringPreservesItsInput() {
        assertEquals("  aB!  ", new SimpleDecoratedString("  aB!  ").getString());
        assertEquals("", new SimpleDecoratedString("").getString());
    }

    @Test
    void reversePreservesLegacyUtf16CodeUnitBehavior() {
        assertEquals("", new ReverseStringDecorator(new SimpleDecoratedString("")).getString());
        assertEquals("!a B", new ReverseStringDecorator(new SimpleDecoratedString("B a!")).getString());
        assertEquals("\uDE00\uD83D", new ReverseStringDecorator(new SimpleDecoratedString("\uD83D\uDE00")).getString());
    }

    @Test
    void sortUsesCharacterOrderAndKeepsDuplicates() {
        assertEquals("", new SortStringDecorator(new SimpleDecoratedString("")).getString());
        assertEquals(" !ABaa", new SortStringDecorator(new SimpleDecoratedString("aB!a A")).getString());
    }

    @Test
    void decoratorsCanBeStackedInEitherOrder() {
        DecoratedString text = new SimpleDecoratedString("b aA");
        assertEquals("baA ", new ReverseStringDecorator(new SortStringDecorator(text)).getString());
        assertEquals(" Aab", new SortStringDecorator(new ReverseStringDecorator(text)).getString());
        assertEquals(text.getString(), new ReverseStringDecorator(new ReverseStringDecorator(text)).getString());
    }
}
