/*
 * To change this template, choose Tools | Templates
 * and open the template in the editor.
 */
package com.robertimpey.springbootexp;

import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;

import java.util.List;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertThrows;

class PrimeServerTest {

    private PrimeGeneratorContext primeGeneratorContext;

    @BeforeEach
    void setUp() {
        primeGeneratorContext = new PrimeGeneratorContext(new EratosthenesBAPrimeGeneratorStrategy());
    }

    @Test
    void getsPrimesUpTo100() {
        List<Integer> expectedPrimes = List.of(2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37, 41, 43, 47, 53, 59, 61, 67, 71, 73, 79, 83, 89, 97);

        List<Integer> generatedPrimes = primeGeneratorContext.getPrimesUpTo(100);

        assertEquals(expectedPrimes, generatedPrimes);
    }

    @Test
    void throwsWhenGettingPrimesUpToANegativeNumber() {
        assertThrows(IllegalArgumentException.class, () -> primeGeneratorContext.getPrimesUpTo(-1));
    }

    @Test
    void getsPrimesUpTo2() {
        List<Integer> expectedPrimes = List.of(2);

        List<Integer> generatedPrimes = primeGeneratorContext.getPrimesUpTo(2);

        assertEquals(expectedPrimes, generatedPrimes);
    }
}
