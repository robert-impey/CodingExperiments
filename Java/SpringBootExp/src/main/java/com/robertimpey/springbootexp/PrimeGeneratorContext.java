package com.robertimpey.springbootexp;

import java.util.List;

/**
 * @author R.Impey
 */
public class PrimeGeneratorContext {

    private final PrimeGeneratorStrategy primeGeneratorStrategy;

    public PrimeGeneratorContext(PrimeGeneratorStrategy primeGeneratorStrategy) {
        this.primeGeneratorStrategy = primeGeneratorStrategy;
    }

    public List<Integer> getPrimesUpTo(int max) {
        return this.primeGeneratorStrategy.getPrimesUpTo(max);
    }
}
