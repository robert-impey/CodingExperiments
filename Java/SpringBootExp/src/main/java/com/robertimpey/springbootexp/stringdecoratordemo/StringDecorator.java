package com.robertimpey.springbootexp.stringdecoratordemo;

public abstract class StringDecorator implements DecoratedString {
    protected DecoratedString decoratedString;

    public StringDecorator(DecoratedString decoratedString) {
        this.decoratedString = decoratedString;
    }
}
