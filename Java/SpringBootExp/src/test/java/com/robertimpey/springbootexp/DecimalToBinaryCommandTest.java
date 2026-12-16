package com.robertimpey.springbootexp;

import org.junit.jupiter.api.Assertions;
import org.junit.jupiter.api.Test;

import java.io.ByteArrayOutputStream;
import java.io.PrintStream;
import picocli.CommandLine;
import picocli.CommandLine.ExitCode;

public class DecimalToBinaryCommandTest {

    /**
     * Builds the expected output string exactly matching the command execution.
     * Includes headings and all rows, using literal '\n' as row terminators.
     */
    private String generateExpectedOutput() {
        StringBuilder sb = new StringBuilder();

        // 1. Simple Approach heading + newline
        sb.append("Simple Approach").append(System.lineSeparator());

        // 2. Simple Approach rows (0-7): Decimal, tab, three-bit zero-padded binary, newline
        for (int i = 0; i <= 7; i++) {
            String binary = Integer.toBinaryString(i);
            // Pad to length 3 with leading zeros
            String paddedBinary = String.format("%3s", binary).replace(' ', '0');
            sb.append(String.format("%d\t%s\n", i, paddedBinary));
        }

        // 3. Recursive Approach heading + newline
        sb.append("Recursive Approach").append(System.lineSeparator());

        // 4. Recursive Approach rows (0-255): Decimal, tab, standard binary string, newline
        for (int i = 0; i <= 255; i++) {
            String binary = Integer.toBinaryString(i);
            sb.append(String.format("%d\t%s\n", i, binary));
        }

        return sb.toString();
    }

    @Test
    void testDecimalToBinaryCommand() {
        ByteArrayOutputStream outContent = new ByteArrayOutputStream();
        PrintStream originalOut = System.out;

        // Redirect System.out
        System.setOut(new PrintStream(outContent));

        try {
            // Execute the command
            CommandLine cmd = new CommandLine(new SubcommandsClasses());
            int exitCode = cmd.execute("decimal-to-binary");

            // Assert exit code 0
            Assertions.assertEquals(ExitCode.OK, exitCode);

            // Assert the entire captured string exactly
            String actualOutput = outContent.toString();
            String expectedOutput = generateExpectedOutput();
            Assertions.assertEquals(expectedOutput, actualOutput);

        } finally {
            // Restore System.out regardless of success or failure
            System.setOut(originalOut);
        }
    }
}
