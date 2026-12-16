package com.robertimpey.springbootexp;

import org.junit.jupiter.api.Test;
import static org.junit.jupiter.api.Assertions.*;
import java.io.ByteArrayOutputStream;
import java.io.PrintStream;

import picocli.CommandLine;

public class MicawberCommandTest {

    @Test
    void testExecuteMicawberSubcommand() {
        ByteArrayOutputStream outContent = new ByteArrayOutputStream();
        PrintStream originalOut = System.out;
        System.setOut(new PrintStream(outContent));

        try {
            com.robertimpey.springbootexp.SubcommandsClasses subcommands = new com.robertimpey.springbootexp.SubcommandsClasses();
            picocli.CommandLine commandLine = new picocli.CommandLine(subcommands);
            
            int exitCode = commandLine.execute("micawber");
            assertEquals(0, exitCode);

        } finally {
            System.setOut(originalOut);
        }

        String expectedOutput = "Income: 20.000\tExpenditure: 19.975\tResult: Happiness\n";
        assertEquals(expectedOutput, outContent.toString());
    }
}
