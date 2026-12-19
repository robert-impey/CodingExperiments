package com.robertimpey.springbootexp;

import java.util.ArrayList;
import java.util.List;
import java.util.concurrent.CountDownLatch;
import java.util.concurrent.Callable;

import com.robertimpey.springbootexp.concurrentincrdecr.Counter;
import com.robertimpey.springbootexp.concurrentincrdecr.CounterRunner;
import picocli.CommandLine.Command;
import picocli.CommandLine.Option;

@Command(
        name = "concurrent-incr-decr",
        mixinStandardHelpOptions = true,
        description = "Run the concurrent increment/decrement experiment.")
public class ConcurrentIncrDecrCommand implements Callable<Integer> {
    @Option(names = "--threads", defaultValue = "100",
            description = "Number of worker threads.")
    private int threads = 100;

    @Option(names = "--cycles", defaultValue = "1000000",
            description = "Cycles performed by each worker.")
    private int cycles = 1_000_000;

    @Override
    public Integer call() throws InterruptedException {
        if (threads < 1) {
            System.err.println("Error: --threads must be greater than zero.");
            return 2;
        }
        if (cycles < 0) {
            System.err.println("Error: --cycles must not be negative.");
            return 2;
        }

        List<CounterRunner> counterRunners = new ArrayList<>();
        Counter counter = new Counter();
        boolean increment = true;
        CountDownLatch countDownLatch = new CountDownLatch(threads);
        Object countingLocker = new Object();

        for (int i = 0; i < threads; i++) {
            counterRunners.add(new CounterRunner(
                    i,
                    counter,
                    increment,
                    countDownLatch,
                    countingLocker,
                    cycles));
            increment = !increment;
        }

        System.out.printf(
                "ID, Mistakes, Increment, Threads, %d, Cycles, %d%n",
                threads,
                cycles);

        List<Thread> workerThreads = new ArrayList<>(threads);
        for (CounterRunner counterRunner : counterRunners) {
            Thread worker = new Thread(counterRunner);
            workerThreads.add(worker);
            worker.start();
        }

        countDownLatch.await();
        for (Thread workerThread : workerThreads) {
            workerThread.join();
        }

        System.out.printf("Final counter value, %d%n", counter.value());
        return 0;
    }
}
