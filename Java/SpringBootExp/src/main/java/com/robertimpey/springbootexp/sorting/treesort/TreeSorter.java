package com.robertimpey.springbootexp.sorting.treesort;

public class TreeSorter {

    public int[] sort(int[] unsorted) {
        if (unsorted.length < 2) {
            return unsorted;
        }

        Tree tree = new Tree(unsorted[0]);
        for (int i = 1; i < unsorted.length; i++) {
            tree.add(unsorted[i]);
        }

        int[] sorted = new int[unsorted.length];
        int i = 0;
        for (int num : tree.traverse()) {
            sorted[i++] = num;
        }

        return sorted;
    }
}
