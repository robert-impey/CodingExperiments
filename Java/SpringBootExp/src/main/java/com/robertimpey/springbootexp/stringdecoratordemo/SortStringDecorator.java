package com.robertimpey.springbootexp.stringdecoratordemo;

import java.util.Arrays;

public class SortStringDecorator extends StringDecorator {
    public SortStringDecorator(DecoratedString decoratedString) {
        super(decoratedString);
    }

    @Override
    public String getString() {
        char[] explode = super.decoratedString.getString().toCharArray();
        Arrays.sort(explode);
        return new String(explode);
    }
}
