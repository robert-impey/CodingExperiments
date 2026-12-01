package com.robertimpey.springbootexp;

import java.util.concurrent.Callable;

import jakarta.annotation.Nonnull;
import picocli.CommandLine.Command;

@Command(name = "binary-search", aliases = {"binarysearch"}, mixinStandardHelpOptions = true, description = "The Binary Search Experiment")
public class BinarySearchCommand implements Callable<Integer> {

    @Override
    public Integer call() {
        final int max = 10;
        final int[] soughtNumbers = {-1, 0, 5, 9, 10};

        int[] values = new int[max];
        for (int i = 0; i < max; i++) {
            values[i] = i;
        }

        for (int soughtNumber : soughtNumbers) {
            System.out.printf("Seeking: %d%n", soughtNumber);

            System.out.print("Searching with a loop: ");
            System.out.println(linearSearch(values, soughtNumber) ? "Found!" : "Not found!");

            System.out.print("Searching with binary search: ");
            System.out.println(binarySearch(values, soughtNumber) ? "Found!" : "Not found!");
        }

        return 0;
    }

    public static boolean linearSearch(@Nonnull int[] values, int target) {
        for (int value : values) {
            if (value == target) {
                return true;
            }
        }
        return false;
    }

    public static boolean binarySearch(@Nonnull int[] sortedValues, int target) {
        int low = 0;
        int high = sortedValues.length - 1;

        while (low <= high) {
            int mid = low + (high - low) / 2;
            if (sortedValues[mid] == target) {
                return true;
            } else if (sortedValues[mid] < target) {
                low = mid + 1;
            } else {
                high = mid - 1;
            }
        }

        return false;
    }
}
