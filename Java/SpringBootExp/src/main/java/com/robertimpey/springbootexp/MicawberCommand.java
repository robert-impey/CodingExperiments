package com.robertimpey.springbootexp;

import picocli.CommandLine.Command;
import java.util.concurrent.Callable;

/**
 * @author rimpey
 */
@Command(name = "micawber", mixinStandardHelpOptions = true, description = "Calculate happiness/misery based on income vs expenditure")
public class MicawberCommand implements Callable<Integer> {

    @Override
    public Integer call() {
        double income = 20.0;
        double expenditure = 19.975;

        String result;
        if (income > expenditure) {
            result = "Happiness";
        } else {
            result = "Misery";
        }

        System.out.printf(
                "Income: %.3f\tExpenditure: %.3f\tResult: %s\n",
                income,
                expenditure,
                result
        );
        
        return 0;
    }
}
