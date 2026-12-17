package com.robertimpey.springbootexp;

import java.util.ArrayList;
import java.util.List;
import java.util.concurrent.Callable;

import picocli.CommandLine.Command;
import picocli.CommandLine.Parameters;

@Command(name = "sum", mixinStandardHelpOptions = true, description = "Calculate sum of integers from 0 to max")
public class SumCommand implements Callable<Integer> {
    @Parameters(arity = "0..*", paramLabel = "MAX")
    private List<String> args = new ArrayList<>();

    @Override
    public Integer call() {
        int max = args.size() == 1 ? Integer.parseInt(args.get(0)) : 10;

        System.out.printf("Max: %d\tLoops: %d\tMultiplication: %d\n", max, loops(max), multiplication(max));
        return 0;
    }

    static int loops(int max) {
        int sum = 0;

        for (int i = 0; i <= max; i++) {
            sum += i;
        }

        return sum;
    }

    static int multiplication(int max) {
        return ((1 + max) * max) / 2;
    }
}
