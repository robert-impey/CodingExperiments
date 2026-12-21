package com.robertimpey.springbootexp.exponentials;

import java.math.BigDecimal;

public class LoopExponentiator extends Exponentiator {
    @Override
    protected BigDecimal calculateOtherValues(double base, int power) {
        BigDecimal result = new BigDecimal(base);

        while (power > 1) {
            result = result.multiply(new BigDecimal(base));
            power--;
        }

        return result;
    }
}
