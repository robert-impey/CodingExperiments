package com.robertimpey.springbootexp;

import java.io.ByteArrayOutputStream;
import java.io.PrintStream;
import java.io.PrintWriter;
import java.io.StringWriter;
import java.nio.charset.StandardCharsets;

import org.junit.jupiter.api.Test;
import picocli.CommandLine;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertTrue;

class StringDecoratorDemoCommandTest {
    @Test
    void printsLegacyDemonstration() {
        assertEquals(".buggeralL ni ecalp sekat 'dooW kliM rednU'\n        .Tabcdeeefghhijklmnoooopqrrstuuvwxyz\nzyxwvuutsrqpoonmlkjiihgfedcaB;.     \n   '.Rdeeeeggiiinnnoorrrssssttuvvv\n   '.Rdeeeeggiiinnnoorrrssssttuvvv\nI should look the same!\n", execute());
    }

    @Test
    void registeredCommandProvidesHelpAndRejectsUnexpectedArguments() {
        StringWriter help = new StringWriter();
        StringWriter errors = new StringWriter();
        CommandLine cli = new CommandLine(new SubcommandsClasses());
        cli.setOut(new PrintWriter(help, true));
        cli.setErr(new PrintWriter(errors, true));

        assertEquals(0, cli.execute("string-decorator-demo", "--help"));
        assertTrue(help.toString().contains("string-decorator-demo"));
        assertEquals(2, cli.execute("string-decorator-demo", "unexpected"));
        assertTrue(errors.toString().contains("unexpected"));
    }

    private static String execute(String... args) {
        ByteArrayOutputStream output = new ByteArrayOutputStream();
        PrintStream originalOut = System.out;
        String[] commandArgs = new String[args.length + 1];
        commandArgs[0] = "string-decorator-demo";
        System.arraycopy(args, 0, commandArgs, 1, args.length);

        try (PrintStream capturedOut = new PrintStream(output, true, StandardCharsets.UTF_8)) {
            System.setOut(capturedOut);
            assertEquals(0, new CommandLine(new SubcommandsClasses()).execute(commandArgs));
        } finally {
            System.setOut(originalOut);
        }

        return output.toString(StandardCharsets.UTF_8).replace("\r\n", "\n");
    }
}
