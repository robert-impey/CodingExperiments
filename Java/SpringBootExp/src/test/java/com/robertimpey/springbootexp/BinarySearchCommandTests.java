package com.robertimpey.springbootexp;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertFalse;
import static org.junit.jupiter.api.Assertions.assertTrue;

import org.junit.jupiter.api.Test;
import picocli.CommandLine;

class BinarySearchCommandTests {

    @Test
    void linearSearchFindsPresentElementsAndRejectsAbsent() {
        int[] values = {0, 1, 2, 3, 4, 5, 6, 7, 8, 9};

        for (int target = 0; target < values.length; target++) {
            assertTrue(BinarySearchCommand.linearSearch(values, target));
        }

        assertFalse(BinarySearchCommand.linearSearch(values, -1));
        assertFalse(BinarySearchCommand.linearSearch(values, 10));
        assertFalse(BinarySearchCommand.linearSearch(new int[0], 0));
    }

    @Test
    void binarySearchFindsPresentElementsAndRejectsAbsent() {
        int[] values = {0, 1, 2, 3, 4, 5, 6, 7, 8, 9};

        for (int target = 0; target < values.length; target++) {
            assertTrue(BinarySearchCommand.binarySearch(values, target));
        }

        assertFalse(BinarySearchCommand.binarySearch(values, -1));
        assertFalse(BinarySearchCommand.binarySearch(values, 10));
        assertFalse(BinarySearchCommand.binarySearch(new int[0], 0));
        assertTrue(BinarySearchCommand.binarySearch(new int[]{42}, 42));
        assertFalse(BinarySearchCommand.binarySearch(new int[]{42}, 7));
    }

    @Test
    void subcommandExecutesSuccessfully() {
        int exitCode = new CommandLine(new SubcommandsClasses()).execute("binary-search");
        assertEquals(0, exitCode);
    }

    @Test
    void treeSortSubcommandExecutesSuccessfully() {
        int exitCode = new CommandLine(new SubcommandsClasses()).execute("tree-sort");
        assertEquals(0, exitCode);
    }
}
