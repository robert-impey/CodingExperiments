package com.robertimpey.springbootexp.stringdecoratordemo;

public class SimpleDecoratedString implements DecoratedString {
    private final String theString;

    public SimpleDecoratedString(String theString) {
        this.theString = theString;
    }

    @Override
    public String getString() {
        return this.theString;
    }
}
