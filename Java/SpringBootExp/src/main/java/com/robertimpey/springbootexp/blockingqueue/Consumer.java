package com.robertimpey.springbootexp.blockingqueue;

import java.util.concurrent.BlockingQueue;
import java.util.concurrent.CountDownLatch;

public class Consumer implements Runnable {
    private final BlockingQueue<String> queue;
    private final CountDownLatch producingCountDownLatch;
    private final CountDownLatch consumingCountDownLatch;
    private int messagesReceived;

    public Consumer(
            BlockingQueue<String> queue,
            CountDownLatch producingCountDownLatch,
            CountDownLatch consumingCountDownLatch) {
        this.queue = queue;
        this.producingCountDownLatch = producingCountDownLatch;
        this.consumingCountDownLatch = consumingCountDownLatch;
    }

    @Override
    public void run() {
        try {
            while (producingCountDownLatch.getCount() > 0 || !queue.isEmpty()) {
                queue.take();
                messagesReceived++;
            }
        } catch (InterruptedException ex) {
            Thread.currentThread().interrupt();
        } finally {
            consumingCountDownLatch.countDown();
        }
    }

    public int getMessagesReceived() {
        return messagesReceived;
    }
}
