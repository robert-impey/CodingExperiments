package com.robertimpey.springbootexp;

import java.util.concurrent.Callable;

import picocli.CommandLine.Command;

@Command(name = "sum-if-357", mixinStandardHelpOptions = true, description = "Sum numbers divisible by 3, 5, or 7")
public class SumIf357Command implements Callable<Integer> {
    private static final int[] VALUES = {0, 1, 3, 5, 7, 10, 50, 100};

    @Override
    public Integer call() throws Exception {
        for (int n : VALUES) {
            System.out.printf("n = %d, sum = %d, sum TR = %d, sum WL = %d%n",
                    n,
                    findSum(n),
                    findSumTr(n),
                    findSumWl(n));
        }
        return 0;
    }

    static int findSum(int n) {
        return findSumAcc(n, 0);
    }

    private static int findSumAcc(int n, int acc) {
        if (n <= 0) {
            return acc;
        }
        if (testN(n)) {
            return findSumAcc(n - 1, acc + n);
        }
        return findSumAcc(n - 1, acc);
    }

    static int findSumTr(int n) {
        return findSumAccTr(n, 0);
    }

    private static int findSumAccTr(int n, int acc) {
        if (n <= 0) {
            return acc;
        }
        if (testN(n)) {
            acc += n;
        }
        return findSumAccTr(n - 1, acc);
    }

    static int findSumWl(int n) {
        int sum = 0;
        while (n > 0) {
            if (testN(n)) {
                sum += n;
            }
            n--;
        }
        return sum;
    }

    private static boolean testN(int n) {
        return n % 3 == 0 || n % 5 == 0 || n % 7 == 0;
    }
}
