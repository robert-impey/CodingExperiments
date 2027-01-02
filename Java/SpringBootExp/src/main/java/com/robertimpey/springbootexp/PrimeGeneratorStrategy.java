package com.robertimpey.springbootexp;

import java.util.List;

/**
 * @author R.Impey
 */
public interface PrimeGeneratorStrategy {
    List<Integer> getPrimesUpTo(int max);
}
