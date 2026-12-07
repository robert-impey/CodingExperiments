
package com.robertimpey.springbootexp.sorting.treesort;

public class TreeSorter {
    /** Sorts the given integer array by inserting each element into a binary search tree and then traversing it in order.
     *
     * @param unsorted the input array (may be empty)
     * @return a new int[] containing the sorted values
     */
    public int[] sort(int[] unsorted) {
        if (unsorted.length < 2) {
            return unsorted; // already "sorted"
        }

        Tree tree = new Tree(unsorted[0]);
        for (int i = 1; i < unsorted.length; i++) {
            tree.add(unsorted[i]);
        }

        int[] sorted = new int[unsorted.length];
        int index = 0;
        // In‑order traversal yields ascending order
        for (int num : tree.traverse()) { 
            sorted[index++] = num;
        }
        return sorted;
    }
}
