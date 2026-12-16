package com.robertimpey.springbootexp;

import org.junit.jupiter.api.Test;

import static org.junit.jupiter.api.Assertions.assertEquals;

class SumIf357CommandTest {
    @Test
    void sumsMatchForRepresentativeValues() {
        int[] values = {0, 1, 3, 5, 7, 10, 50, 100};

        for (int value : values) {
            assertEquals(findExpected(value), SumIf357Command.findSum(value));
            assertEquals(findExpected(value), SumIf357Command.findSumTr(value));
            assertEquals(findExpected(value), SumIf357Command.findSumWl(value));
        }
    }

    private static int findExpected(int n) {
        int sum = 0;
        for (int i = 1; i <= n; i++) {
            if (i % 3 == 0 || i % 5 == 0 || i % 7 == 0) {
                sum += i;
            }
        }
        return sum;
    }
}
