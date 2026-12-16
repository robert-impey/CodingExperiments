package com.robertimpey.springbootexp;

import java.io.ByteArrayOutputStream;
import java.io.PrintStream;

import org.junit.jupiter.api.Test;
import picocli.CommandLine;

import static org.junit.jupiter.api.Assertions.assertEquals;

class DifferencingCommandTest {
    @Test
    void subcommandPrintsDifferences() {
        ByteArrayOutputStream output = new ByteArrayOutputStream();
        PrintStream originalOut = System.out;
        int exitCode;

        try {
            System.setOut(new PrintStream(output));
            exitCode = new CommandLine(new SubcommandsClasses()).execute("differencing");
        } finally {
            System.setOut(originalOut);
        }

        assertEquals(0, exitCode);
        assertEquals("2.000000 - 1.000000 = 1.000000\n3.000000 - 2.000000 = 1.000000\n4.000000 - 3.000000 = 1.000000\n5.000000 - 4.000000 = 1.000000\n6.000000 - 5.000000 = 1.000000\n7.000000 - 6.000000 = 1.000000\n8.000000 - 7.000000 = 1.000000\n9.000000 - 8.000000 = 1.000000\n10.000000 - 9.000000 = 1.000000\n", output.toString());
    }
}
