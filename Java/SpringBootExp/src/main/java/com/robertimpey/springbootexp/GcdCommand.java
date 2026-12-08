package com.robertimpey.springbootexp;

import java.util.concurrent.Callable;

import picocli.CommandLine.*;

@Command(name = "gcd", aliases = {"gcds"}, mixinStandardHelpOptions = true, description = "Compute GCD and LCM of two numbers")
public class GcdCommand implements Callable<Integer> {
    @Option(names = {"--a", "-a"}, description = "First integer", arity = "1") private int a;
    @Option(names = {"--b", "-b"}, description = "Second integer", arity = "1") private int b;

    @Override
    public Integer call() throws Exception {
        com.robertimpey.springbootexp.Gcd.GcdFinderContext gfc = new com.robertimpey.springbootexp.Gcd.GcdFinderContext(new com.robertimpey.springbootexp.Gcd.RecursiveEuclidGcdFinder());
        int gcd = gfc.findGcd(a, b);
        System.out.printf("gcd(%d, %d) = %d\n", a, b, gcd);

        long product = (long)a * b;
        long absProduct = Math.abs(product);
        int lcm = (int)(absProduct / gcd);
        System.out.printf("lcm(%d, %d) = %d\n", a, b, lcm);
        return 0;
    }
}
