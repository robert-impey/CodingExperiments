package com.robertimpey.springbootexp.sorting.treesort;

import static org.junit.jupiter.api.Assertions.assertArrayEquals;
import static org.junit.jupiter.api.Assertions.assertNotNull;
import static org.junit.jupiter.api.Assertions.assertThrows;

import java.util.Arrays;
import org.junit.jupiter.api.Test;

class TreeSorterTest {

    private final TreeSorter treeSorter = new TreeSorter();

    @Test
    void sortsEmptyArray() {
        assertArrayEquals(new int[0], treeSorter.sort(new int[0]));
    }

    @Test
    void sortsSingletonArray() {
        assertArrayEquals(new int[] { 1 }, treeSorter.sort(new int[] { 1 }));
    }

    @Test
    void sortsUnsortedArray() {
        assertArrayEquals(
            new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 },
            treeSorter.sort(new int[] { 9, 3, 4, 7, 8, 2, 1, 6, 5 })
        );
    }

    @Test
    void sortsArrayWithDuplicates() {
        assertArrayEquals(
            new int[] { 1, 1, 2, 3, 3, 4, 5, 6, 7, 8, 9, 9 },
            treeSorter.sort(new int[] { 9, 3, 4, 3, 7, 8, 2, 1, 1, 6, 9, 5 })
        );
    }

    // All identical elements
    @Test
    void sortsArrayWithAllDuplicates() {
        int[] input = { 5, 5, 5, 5 };
        int[] expected = { 5, 5, 5, 5 };
        assertArrayEquals(expected, treeSorter.sort(input));
    }

    // Already sorted array
    @Test
    void sortsPreSortedArray() {
        int[] input = { 1, 2, 3, 4, 5 };
        int[] expected = { 1, 2, 3, 4, 5 };
        assertArrayEquals(expected, treeSorter.sort(input));
    }

    // Reverse sorted array
    @Test
    void sortsReverseSortedArray() {
        int[] input = { 9, 8, 7, 6, 5 };
        int[] expected = { 5, 6, 7, 8, 9 };
        assertArrayEquals(expected, treeSorter.sort(input));
    }

    // Large array with many duplicates
    @Test
    void sortsLargeArrayWithFrequentDuplicates() {
        int size = 10_000;
        int[] input = new int[size];
        Arrays.fill(input, 1); // most elements are 1
        // Add a few distinct values at the beginning for variety
        for (int i = 0; i < 5; i++) {
            input[i] = 100 - i;
        }
        int[] expected = input.clone();
        Arrays.sort(expected);
        assertArrayEquals(expected, treeSorter.sort(input));
    }

    // Negative numbers
    @Test
    void sortsArrayWithNegativeNumbers() {
        int[] input = { -3, -1, 0, 2, -4 };
        int[] expected = { -4, -3, -1, 0, 2 };
        assertArrayEquals(expected, treeSorter.sort(input));
    }

    // Mixed positive & negative with zero
    @Test
    void sortsMixedSignsIncludingZero() {
        int[] input = { -5, 0, 3, -2, 7 };
        int[] expected = { -5, -2, 0, 3, 7 };
        assertArrayEquals(expected, treeSorter.sort(input));
    }

    // Very large integer values
    @Test
    void sortsWithExtremeIntegers() {
        int[] input = { Integer.MAX_VALUE, Integer.MIN_VALUE, 42 };
        int[] expected = { Integer.MIN_VALUE, 42, Integer.MAX_VALUE };
        assertArrayEquals(expected, treeSorter.sort(input));
    }

    // Null input (expected failure)
    @Test
    void rejectsNullInput() {
        assertNotNull(
            assertThrows(NullPointerException.class, () ->
                treeSorter.sort(null)
            )
        );
    }

    // Single-element array with duplicate root value
    @Test
    void sortsSingletonWithDuplicateRoot() {
        int[] input = { 7, 7 };
        int[] expected = { 7, 7 };
        assertArrayEquals(expected, treeSorter.sort(input));
    }
}
