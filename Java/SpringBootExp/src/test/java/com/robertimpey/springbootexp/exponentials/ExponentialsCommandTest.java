package com.robertimpey.springbootexp.exponentials;

import java.io.ByteArrayOutputStream;
import java.io.PrintStream;
import java.nio.charset.StandardCharsets;

import org.junit.jupiter.api.Test;
import picocli.CommandLine;

import com.robertimpey.springbootexp.SubcommandsClasses;

import static org.junit.jupiter.api.Assertions.assertEquals;

class ExponentialsCommandTest {
    @Test
    void defaultArgumentsCalculatePowers() {
        String output = execute("exponentials");

        assertEquals("2.000000 ^ 8 = 256.000000 = 256.000000 = 256.000000" + System.lineSeparator(), output);
    }

    @Test
    void suppliedArgumentsCalculatePowers() {
        String output = execute("exponentials", "3", "-2");

        assertEquals("3.000000 ^ -2 = 0.111111 = 0.111111 = 0.111111" + System.lineSeparator(), output);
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
