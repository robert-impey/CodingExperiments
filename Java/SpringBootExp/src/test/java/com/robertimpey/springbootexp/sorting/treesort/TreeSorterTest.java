package com.robertimpey.springbootexp.sorting.treesort;

import static org.junit.jupiter.api.Assertions.assertArrayEquals;

import org.junit.jupiter.api.Test;

class TreeSorterTest {

    private final TreeSorter treeSorter = new TreeSorter();

    @Test
    void sortsEmptyArray() {
        assertArrayEquals(new int[0], treeSorter.sort(new int[0]));
    }

    @Test
    void sortsSingletonArray() {
        assertArrayEquals(new int[]{1}, treeSorter.sort(new int[]{1}));
    }

    @Test
    void sortsUnsortedArray() {
        assertArrayEquals(new int[]{1, 2, 3, 4, 5, 6, 7, 8, 9},
                treeSorter.sort(new int[]{9, 3, 4, 7, 8, 2, 1, 6, 5}));
    }

    @Test
    void sortsArrayWithDuplicates() {
        assertArrayEquals(new int[]{1, 1, 2, 3, 3, 4, 5, 6, 7, 8, 9, 9},
                treeSorter.sort(new int[]{9, 3, 4, 3, 7, 8, 2, 1, 1, 6, 9, 5}));
    }
}
