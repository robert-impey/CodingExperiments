package com.robertimpey.springbootexp.exponentials;

import java.util.ArrayList;
import java.util.List;
import java.util.concurrent.Callable;

import picocli.CommandLine.Command;
import picocli.CommandLine.Parameters;

@Command(name = "exponentials", mixinStandardHelpOptions = true,
        description = "Calculate an exponential with loop, squaring, and recursive implementations")
public class ExponentialsCommand implements Callable<Integer> {
    @Parameters(arity = "0..2", paramLabel = "ARG")
    private List<String> args = new ArrayList<>();

    @Override
    public Integer call() {
        if (args.size() == 1) {
            throw new IllegalArgumentException("Provide both BASE and POWER, or provide neither.");
        }

        double base = args.isEmpty() ? 2.0 : Double.parseDouble(args.get(0));
        int power = args.isEmpty() ? 8 : Integer.parseInt(args.get(1));

        Exponentiator loops = new LoopExponentiator();
        Exponentiator squaring = new SquaringExponentiator();
        Exponentiator recursive = new RecursiveExponentiator();

        System.out.printf(
                "%f ^ %d = %f = %f = %f%n",
                base, power,
                loops.calculate(base, power).doubleValue(),
                squaring.calculate(base, power).doubleValue(),
                recursive.calculate(base, power).doubleValue());
        return 0;
    }
}
