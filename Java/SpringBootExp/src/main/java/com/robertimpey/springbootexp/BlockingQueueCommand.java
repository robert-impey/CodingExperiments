package com.robertimpey.springbootexp;

import java.util.concurrent.Callable;

import picocli.CommandLine.Command;

@Command(name = "blocking-queue", mixinStandardHelpOptions = true, description = "Run a blocking queue producer-consumer experiment")
public class BlockingQueueCommand implements Callable<Integer> {
    @Override
    public Integer call() throws Exception {
        if (numberOfProducers < 1) {
            throw new IllegalArgumentException("Number of producers must be at least 1");
        }
        if (numberOfMessages < 0) {
            throw new IllegalArgumentException("Number of messages must not be negative");
        }
        if (queueCapacity < 1) {
            throw new IllegalArgumentException("Queue capacity must be at least 1");
        }
        
        int expectedMessagesConsumed = numberOfProducers * numberOfMessages;
        java.util.concurrent.BlockingQueue<String> queue = new java.util.concurrent.ArrayBlockingQueue<>(queueCapacity, accessFairness);
        java.util.concurrent.CountDownLatch producingCountDownLatch = new java.util.concurrent.CountDownLatch(numberOfProducers);
        java.util.concurrent.CountDownLatch consumingCountDownLatch = new java.util.concurrent.CountDownLatch(1);
        
        long start = System.nanoTime();
        java.util.concurrent.ThreadFactory threadFactory = java.util.concurrent.Executors.defaultThreadFactory();
        java.util.concurrent.CountDownLatch startLatch = new java.util.concurrent.CountDownLatch(1);
        java.util.concurrent.atomic.AtomicInteger messagesReceived = new java.util.concurrent.atomic.AtomicInteger();
        
        Thread consumer = threadFactory.newThread(() -> {
            try {
                startLatch.await();
                while (producingCountDownLatch.getCount() > 0 || !queue.isEmpty()) {
                    queue.take();
                    messagesReceived.incrementAndGet();
                }
            } catch (InterruptedException ex) {
                Thread.currentThread().interrupt();
            } finally {
                consumingCountDownLatch.countDown();
            }
        });
        consumer.start();
        
        java.util.List<Thread> producers = new java.util.ArrayList<>(numberOfProducers);
        for (int producerId = 0; producerId < numberOfProducers; producerId++) {
            int id = producerId;
            Thread producer = threadFactory.newThread(() -> {
                try {
                    startLatch.await();
                    for (int messageId = 0; messageId < numberOfMessages; messageId++) {
                        queue.put(id + " " + messageId);
                    }
                } catch (InterruptedException ex) {
                    Thread.currentThread().interrupt();
                } finally {
                    producingCountDownLatch.countDown();
                }
            });
            producers.add(producer);
            producer.start();
        }
        
        startLatch.countDown();
        try {
            consumingCountDownLatch.await();
            for (Thread producer : producers) {
                producer.join();
            }
            consumer.join();
        } catch (InterruptedException ex) {
            Thread.currentThread().interrupt();
            throw ex;
        }
        
        long stop = System.nanoTime();
        int received = messagesReceived.get();
        System.out.printf(
            "Messages received: %d\tExpected Messages: %d\tDiff: %d\tTime: %f%n",
            received,
            expectedMessagesConsumed,
            Math.abs(received - expectedMessagesConsumed),
            (stop - start) / 1000000000.0);
        return 0;
    }

    @picocli.CommandLine.Option(names = {"-p", "--producers"}, description = "Number of producer threads", defaultValue = "100")
    private int numberOfProducers;
    
    @picocli.CommandLine.Option(names = {"-m", "--messages"}, description = "Messages per producer", defaultValue = "500")
    private int numberOfMessages;
    
    @picocli.CommandLine.Option(names = {"-c", "--capacity"}, description = "Blocking queue capacity", defaultValue = "100")
    private int queueCapacity;
    
    @picocli.CommandLine.Option(names = {"--fair"}, description = "Use fair queue access", negatable = true, defaultValue = "true")
    private boolean accessFairness;
}
