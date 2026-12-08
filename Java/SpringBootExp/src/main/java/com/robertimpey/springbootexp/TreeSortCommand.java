package com.robertimpey.springbootexp;

import com.robertimpey.springbootexp.sorting.treesort.TreeSorter;
import java.util.concurrent.Callable;
import picocli.CommandLine.Command;

@Command(
    name = "tree-sort",
    aliases = { "treesort" },
    mixinStandardHelpOptions = true,
    description = "The Tree Sort Experiment"
)
public class TreeSortCommand implements Callable<Integer> {

    @Override
    public Integer call() {
        int[] unsorted = { 9, 3, 4, 7, 8, 2, 1, 6, 5 };
        int[] sorted = new TreeSorter().sort(unsorted);

        for (int num : sorted) {
            System.out.print(num + " ");
        }
        System.out.println();

        return 0;
    }
}
