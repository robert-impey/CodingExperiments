package com.robertimpey.springbootexp.farmyardpolymorphism;

import java.io.ByteArrayOutputStream;
import java.io.PrintStream;
import java.nio.charset.StandardCharsets;

import org.junit.jupiter.api.Test;
import picocli.CommandLine;

import com.robertimpey.springbootexp.SubcommandsClasses;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertThrows;

class FarmyardPolymorphismTest {
    @Test
    void animalImplementationsSpeakAsLegacyClasses() {
        assertEquals("Meow!", new Cat().speak());
        assertEquals("Woof!", new Dog().speak());
    }

    @Test
    void switchableAnimalPreservesSupportedAndUnknownSpecies() throws Exception {
        assertEquals("Woof!", new SwitchableAnimal("dog").speak());
        assertEquals("Meow!", new SwitchableAnimal("cat").speak());
        assertEquals("I'm not sure what I am!",
                assertThrows(Exception.class, () -> new SwitchableAnimal("horse").speak()).getMessage());
    }

    @Test
    void subcommandPrintsLegacyBehavior() {
        ByteArrayOutputStream output = new ByteArrayOutputStream();
        PrintStream originalOut = System.out;

        try (PrintStream capturedOut = new PrintStream(output, true, StandardCharsets.UTF_8)) {
            System.setOut(capturedOut);
            assertEquals(0, new CommandLine(new SubcommandsClasses()).execute("farmyard-polymorphism"));
        } finally {
            System.setOut(originalOut);
        }

        assertEquals(
                "Doing it with a switch statement." + System.lineSeparator()
                        + "Woof!" + System.lineSeparator()
                        + "Meow!" + System.lineSeparator()
                        + "With polymorphism." + System.lineSeparator()
                        + "Meow!" + System.lineSeparator()
                        + "Woof!" + System.lineSeparator(),
                output.toString(StandardCharsets.UTF_8));
    }
}
