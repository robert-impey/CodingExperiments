package com.robertimpey.springbootexp;

import java.io.ByteArrayOutputStream;
import java.io.PrintStream;
import java.nio.charset.StandardCharsets;

import org.junit.jupiter.api.Test;
import picocli.CommandLine;

import static org.junit.jupiter.api.Assertions.assertEquals;

class SumCommandTest {
    @Test
    void printsDefaultMaximumWhenNoArgumentsAreProvided() {
        assertEquals("Max: 10\tLoops: 55\tMultiplication: 55\n", execute());
    }

    @Test
    void printsSumsForOneExplicitMaximum() {
        assertEquals("Max: 5\tLoops: 15\tMultiplication: 15\n", execute("5"));
    }

    @Test
    void usesDefaultMaximumWhenMultipleArgumentsAreProvided() {
        assertEquals("Max: 10\tLoops: 55\tMultiplication: 55\n", execute("5", "6"));
    }

    @Test
    void preservesDifferentNegativeInputResults() {
        assertEquals(0, SumCommand.loops(-2));
        assertEquals(1, SumCommand.multiplication(-2));
    }

    private static String execute(String... args) {
        ByteArrayOutputStream output = new ByteArrayOutputStream();
        PrintStream originalOut = System.out;

        try (PrintStream capturedOut = new PrintStream(output, true, StandardCharsets.UTF_8)) {
            System.setOut(capturedOut);
            assertEquals(0, new CommandLine(new SumCommand()).execute(args));
        } finally {
            System.setOut(originalOut);
        }

        return output.toString(StandardCharsets.UTF_8);
    }
}
