package com.robertimpey.springbootexp;

import java.util.concurrent.Callable;

import picocli.CommandLine.Command;

@Command(name = "switch-vs-if", mixinStandardHelpOptions = true, description = "Compare switch and if statement performance.")
public class SwitchVsIfCommand implements Callable<Integer> {
    @Override
    public Integer call() throws Exception {
        if (iterations <= 0) {
            throw new IllegalArgumentException("--iterations must be greater than zero.");
        }

        final int choices = 5;
        final java.util.Random r = seed == null ? new java.util.Random() : new java.util.Random(seed);
        int[] randoms = new int[iterations];
        for (int i = 0; i < iterations; i++) {
            randoms[i] = r.nextInt(choices);
        }

        int[] switchCounts = {0, 0, 0, 0, 0};
        final long startCase = System.nanoTime();
        for (int i = 0; i < iterations; i++) {
            switch (randoms[i]) {
                case 0 -> switchCounts[0]++;
                case 1 -> switchCounts[1]++;
                case 2 -> switchCounts[2]++;
                case 3 -> switchCounts[3]++;
                case 4 -> switchCounts[4]++;
                default -> throw new IndexOutOfBoundsException();
            }
        }
        final long endCase = System.nanoTime();

        System.out.println("Switch counts: " );
        for (int i = 0; i < choices; i++) {
            System.out.printf("Case: %d\tCounts: %d\n", i, switchCounts[i]);
        }
        if (!noTiming) {
            System.out.printf("Nanoseconds: %d\n", endCase - startCase);
        }

        int[] ifCounts = {0, 0, 0, 0, 0};
        final long startIf = System.nanoTime();
        for (int i = 0; i < iterations; i++) {
            if (randoms[i] == 0) {
                ifCounts[0]++;
            } else if (randoms[i] == 1) {
                ifCounts[1]++;
            } else if (randoms[i] == 2) {
                ifCounts[2]++;
            } else if (randoms[i] == 3) {
                ifCounts[3]++;
            } else if (randoms[i] == 4) {
                ifCounts[4]++;
            } else {
                throw new IndexOutOfBoundsException();
            }
        }
        final long endIf = System.nanoTime();

        System.out.println("If counts: " );
        for (int i = 0; i < choices; i++) {
            System.out.printf("Case: %d\tCounts: %d\n", i, ifCounts[i]);
        }
        if (!noTiming) {
            System.out.printf("Nanoseconds: %d\n", endIf - startIf);
        }
        return 0;
    }

    @picocli.CommandLine.Option(names = "--seed", description = "Seed the random input for repeatable runs.")
    private Long seed;

    @picocli.CommandLine.Option(names = "--iterations", defaultValue = "1000000", description = "Number of random values to compare.")
    private int iterations = (int) Math.pow(10, 6);

    @picocli.CommandLine.Option(names = "--no-timing", description = "Omit variable timing output, useful for repeatable checks.")
    private boolean noTiming;
}
