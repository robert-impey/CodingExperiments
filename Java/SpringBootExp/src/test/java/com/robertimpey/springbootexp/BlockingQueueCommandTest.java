package com.robertimpey.springbootexp;

import java.io.ByteArrayOutputStream;
import java.io.PrintStream;
import java.nio.charset.StandardCharsets;
import java.util.regex.Pattern;

import org.junit.jupiter.api.Test;
import picocli.CommandLine;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertTrue;

class BlockingQueueCommandTest {
    @Test
    void producersAndConsumer() {
        String output = execute("blocking-queue", "--producers", "10", "--messages", "50", "--capacity", "1");
        Pattern summary = Pattern.compile(
            "^Messages received: 500\\tExpected Messages: 500\\tDiff: 0\\tTime: [0-9]+\\.[0-9]{6}\\r?\\n?$");
        assertTrue(summary.matcher(output).matches(), "Unexpected output: " + output);
    }

    private static String execute(String... args) {
        ByteArrayOutputStream output = new ByteArrayOutputStream();
        PrintStream originalOut = System.out;

        try (PrintStream capturedOut = new PrintStream(output, true, StandardCharsets.UTF_8)) {
            System.setOut(capturedOut);
            assertEquals(0, new CommandLine(new SubcommandsClasses()).execute(args));
        } finally {
            System.setOut(originalOut);
        }

        return output.toString(StandardCharsets.UTF_8);
    }
}
