package com.robertimpey.springbootexp;

import java.io.ByteArrayOutputStream;
import java.io.PrintStream;

import org.junit.jupiter.api.Test;
import picocli.CommandLine;

import static org.junit.jupiter.api.Assertions.assertEquals;

class TwelveDaysOfChristmasCommandTest {
    @Test
    void subcommandPrintsTheOriginalTotal() {
        ByteArrayOutputStream output = new ByteArrayOutputStream();
        PrintStream originalOut = System.out;
        int exitCode;

        try {
            System.setOut(new PrintStream(output));
            exitCode = new CommandLine(new SubcommandsClasses()).execute("twelve-days-of-christmas");
        } finally {
            System.setOut(originalOut);
        }

        assertEquals(0, exitCode);
        assertEquals("The total number of items: 364" + System.lineSeparator(), output.toString());
    }
}