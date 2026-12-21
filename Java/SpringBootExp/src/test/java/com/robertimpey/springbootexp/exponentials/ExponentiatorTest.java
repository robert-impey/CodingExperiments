package com.robertimpey.springbootexp.exponentials;

import java.math.BigDecimal;

import org.junit.jupiter.api.Test;

import static org.junit.jupiter.api.Assertions.assertEquals;

class ExponentiatorTest {
    private final Exponentiator[] exponentiators = {
            new LoopExponentiator(),
            new SquaringExponentiator(),
            new RecursiveExponentiator()
    };

    @Test
    void matchesForPositiveZeroAndNegativePowers() {
        for (Exponentiator exponentiator : exponentiators) {
            assertEquals(0, new BigDecimal("1").compareTo(exponentiator.calculate(2.0, 0)));
            assertEquals(0, new BigDecimal("2.0").compareTo(exponentiator.calculate(2.0, 1)));
            assertEquals(0, new BigDecimal("256").compareTo(exponentiator.calculate(2.0, 8)));
            assertEquals(0, new BigDecimal("0.125").compareTo(exponentiator.calculate(2.0, -3)));
        }
    }

    @Test
    void matchesForSmallFractionalBase() {
        for (Exponentiator exponentiator : exponentiators) {
            assertEquals(0.25, exponentiator.calculate(0.5, 2).doubleValue(), 0.000001);
            assertEquals(4.0, exponentiator.calculate(0.5, -2).doubleValue(), 0.000001);
        }
    }
}
