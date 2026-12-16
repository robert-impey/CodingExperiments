package com.robertimpey.springbootexp;

import picocli.CommandLine;
import java.util.concurrent.Callable;

@CommandLine.Command(name = "differencing")
public class DifferencingCommand implements Callable<Integer> {

    @Override
    public Integer call() throws Exception {
        double[] data = new double[]{1, 2, 3, 4, 5, 6, 7, 8, 9, 10};

        for (int i = 1; i < data.length; i++) {
            // Original printDifference logic:
            System.out.printf("%f - %f = %f\n", data[i], data[i - 1], data[i] - data[i - 1]);
        }

        return 0;
    }
}
