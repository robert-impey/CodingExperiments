package com.robertimpey.springbootexp.blockingqueue;

import java.util.concurrent.BlockingQueue;
import java.util.concurrent.CountDownLatch;

public class Producer implements Runnable {
    private final int id;
    private final int numberOfMessages;
    private final BlockingQueue<String> queue;
    private final CountDownLatch countDownLatch;

    public Producer(
            int id,
            int numberOfMessages,
            BlockingQueue<String> queue,
            CountDownLatch countDownLatch) {
        this.id = id;
        this.numberOfMessages = numberOfMessages;
        this.queue = queue;
        this.countDownLatch = countDownLatch;
    }

    @Override
    public void run() {
        try {
            for (int messageId = 0; messageId < numberOfMessages; messageId++) {
                queue.put(id + " " + messageId);
            }
        } catch (InterruptedException ex) {
            Thread.currentThread().interrupt();
        } finally {
            countDownLatch.countDown();
        }
    }
}
