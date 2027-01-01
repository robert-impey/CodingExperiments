package com.robertimpey.springbootexp;

import java.io.ByteArrayOutputStream;
import java.io.PrintStream;
import java.io.PrintWriter;
import java.io.StringWriter;
import java.nio.charset.StandardCharsets;
import java.util.Arrays;

import org.junit.jupiter.api.Test;
import picocli.CommandLine;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertFalse;
import static org.junit.jupiter.api.Assertions.assertTrue;

class EulerCommandTest {
    @Test
    void runsEuler1() {
        assertEquals("233168\n".replace("\n", System.lineSeparator()), execute("1"));
    }

    @Test
    void runsEuler2() {
        assertEquals("4613732\n".replace("\n", System.lineSeparator()), execute("2"));
    }

    @Test
    void runsEmptyEuler3() {
        assertEquals("".replace("\n", System.lineSeparator()), execute("3"));
    }

    @Test
    void registeredCommandProvidesHelp() {
        StringWriter output = new StringWriter();
        CommandLine cli = new CommandLine(new SubcommandsClasses());
        cli.setOut(new PrintWriter(output, true));

        assertEquals(0, cli.execute("euler", "--help"));
        assertTrue(output.toString().contains("PROBLEM"));
    }

    @Test
    void rejectsMissingInvalidUnsupportedAndExtraArguments() {
        String[][] invalidArguments = {
            {"euler"},
            {"euler", "not-a-number"},
            {"euler", "0"},
            {"euler", "4"},
            {"euler", "1", "2"}
        };
        for (String[] arguments : invalidArguments) {
            StringWriter errors = new StringWriter();
            CommandLine cli = new CommandLine(new SubcommandsClasses());
            cli.setErr(new PrintWriter(errors, true));

            assertEquals(2, cli.execute(arguments), Arrays.toString(arguments));
            assertFalse(errors.toString().isBlank(), Arrays.toString(arguments));
        }
    }

    private static String execute(String... args) {
        ByteArrayOutputStream output = new ByteArrayOutputStream();
        PrintStream originalOut = System.out;

        try (PrintStream capturedOut = new PrintStream(output, true, StandardCharsets.UTF_8)) {
            System.setOut(capturedOut);
            assertEquals(0, new CommandLine(new EulerCommand()).execute(args));
        } finally {
            System.setOut(originalOut);
        }

        return output.toString(StandardCharsets.UTF_8);
    }
}
