package com.robertimpey.springbootexp;

import java.io.ByteArrayOutputStream;
import java.io.PrintStream;
import java.nio.charset.StandardCharsets;

import org.junit.jupiter.api.Test;
import picocli.CommandLine;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertTrue;

class ConcurrentIncrDecrCommandTest {
    @Test
    void subcommandCompletesWithBalancedCounter() {
        String output = execute(
                "concurrent-incr-decr",
                "--threads", "4",
                "--cycles", "100");

        assertTrue(output.contains("ID, Mistakes, Increment, Threads, 4, Cycles, 100"));
        assertTrue(output.contains("Final counter value, 0"));
    }

    @Test
    void rejectsNonPositiveThreadCount() {
        ByteArrayOutputStream errorOutput = new ByteArrayOutputStream();
        PrintStream originalErr = System.err;

        try (PrintStream capturedErr =
                     new PrintStream(errorOutput, true, StandardCharsets.UTF_8)) {
            System.setErr(capturedErr);
            int exitCode = new CommandLine(new ConcurrentIncrDecrCommand())
                    .execute("--threads", "0", "--cycles", "1");
            assertEquals(2, exitCode);
        } finally {
            System.setErr(originalErr);
        }

        String error = errorOutput.toString(StandardCharsets.UTF_8);
        assertTrue(error.contains("--threads must be greater than zero."));
        assertTrue(!error.contains("IllegalArgumentException"));
        assertTrue(!error.contains("\tat "));
    }

    private static String execute(String... args) {
        ByteArrayOutputStream output = new ByteArrayOutputStream();
        PrintStream originalOut = System.out;

        try (PrintStream capturedOut =
                     new PrintStream(output, true, StandardCharsets.UTF_8)) {
            System.setOut(capturedOut);
            assertEquals(
                    0,
                    new CommandLine(new SubcommandsClasses()).execute(args));
        } finally {
            System.setOut(originalOut);
        }

        return output.toString(StandardCharsets.UTF_8);
    }
}
