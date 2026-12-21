package com.robertimpey.springbootexp.exponentials;

import java.math.BigDecimal;
import java.math.MathContext;

public abstract class Exponentiator {
    public BigDecimal calculate(double base, int power) {
        if (power == 0) {
            return BigDecimal.ONE;
        }

        if (power == 1) {
            return new BigDecimal(base);
        }

        if (power < 0) {
            return BigDecimal.ONE.divide(calculate(base, -power), MathContext.DECIMAL128);
        }

        return calculateOtherValues(base, power);
    }

    protected abstract BigDecimal calculateOtherValues(double base, int power);
}
