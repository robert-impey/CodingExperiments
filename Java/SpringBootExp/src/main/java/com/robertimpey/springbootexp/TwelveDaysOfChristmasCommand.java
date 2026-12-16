package com.robertimpey.springbootexp;

import java.util.concurrent.Callable;

import picocli.CommandLine.Command;

@Command(name = "twelve-days-of-christmas", mixinStandardHelpOptions = true, description = "Count the total number of items in the Twelve Days of Christmas")
public class TwelveDaysOfChristmasCommand implements Callable<Integer> {
    @Override
    public Integer call() {
        int totalNumberOfItems = 0;

        for (int dayOfChristmas = 1; dayOfChristmas <= 12; dayOfChristmas++) {
            for (int numberOfItems = 1; numberOfItems <= dayOfChristmas; numberOfItems++) {
                totalNumberOfItems += numberOfItems;
            }
        }

        System.out.println("The total number of items: " + totalNumberOfItems);
        return 0;
    }
}