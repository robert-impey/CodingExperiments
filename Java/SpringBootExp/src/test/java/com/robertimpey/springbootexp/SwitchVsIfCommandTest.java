package com.robertimpey.springbootexp;

import java.io.ByteArrayOutputStream;
import java.io.PrintStream;
import java.nio.charset.StandardCharsets;

import org.junit.jupiter.api.Test;
import picocli.CommandLine;

import static org.junit.jupiter.api.Assertions.assertEquals;

class SwitchVsIfCommandTest {
    @Test
    void seededCountsMatchForOneIteration() {
        assertEquals("Switch counts: \r\nCase: 0\tCounts: 1\nCase: 1\tCounts: 0\nCase: 2\tCounts: 0\nCase: 3\tCounts: 0\nCase: 4\tCounts: 0\nIf counts: \r\nCase: 0\tCounts: 1\nCase: 1\tCounts: 0\nCase: 2\tCounts: 0\nCase: 3\tCounts: 0\nCase: 4\tCounts: 0\n", execute("--seed", "0", "--iterations", "1", "--no-timing"));
    }

    private static String execute(String... args) {
        ByteArrayOutputStream output = new ByteArrayOutputStream();
        PrintStream originalOut = System.out;

        try (PrintStream capturedOut = new PrintStream(output, true, StandardCharsets.UTF_8)) {
            System.setOut(capturedOut);
            assertEquals(0, new CommandLine(new SwitchVsIfCommand()).execute(args));
        } finally {
            System.setOut(originalOut);
        }

        return output.toString(StandardCharsets.UTF_8);
    }
}
