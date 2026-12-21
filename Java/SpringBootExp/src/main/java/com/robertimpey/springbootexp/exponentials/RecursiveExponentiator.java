package com.robertimpey.springbootexp.exponentials;

import java.math.BigDecimal;

public class RecursiveExponentiator extends Exponentiator {
    @Override
    protected BigDecimal calculateOtherValues(double base, int power) {
        return new BigDecimal(base).multiply(calculate(base, power - 1));
    }
}
