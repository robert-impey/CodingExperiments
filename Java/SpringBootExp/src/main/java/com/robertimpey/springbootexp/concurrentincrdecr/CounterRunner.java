package com.robertimpey.springbootexp.concurrentincrdecr;

import java.util.concurrent.CountDownLatch;

public class CounterRunner implements Runnable {
    private final int id;
    private final Counter counter;
    private final boolean increment;
    private final CountDownLatch countDownLatch;
    private final Object countingLocker;
    private final int cycles;

    public CounterRunner(
            int id,
            Counter counter,
            boolean increment,
            CountDownLatch countDownLatch,
            Object countingLocker,
            int cycles) {
        this.id = id;
        this.counter = counter;
        this.increment = increment;
        this.countDownLatch = countDownLatch;
        this.countingLocker = countingLocker;
        this.cycles = cycles;
    }

    @Override
    public void run() {
        int mistakes = 0;

        for (int i = 0; i < cycles; i++) {
            int expectedValue;
            int currentValue;

            synchronized (countingLocker) {
                expectedValue = counter.value() + (increment ? 1 : -1);

                if (increment) {
                    counter.increment();
                } else {
                    counter.decrement();
                }

                currentValue = counter.value();
            }

            if (currentValue != expectedValue) {
                mistakes++;
            }
        }

        System.out.printf(
                "%d, %d, %s%n",
                id,
                mistakes,
                increment ? "Increment" : "Decrement");
        countDownLatch.countDown();
    }
}
