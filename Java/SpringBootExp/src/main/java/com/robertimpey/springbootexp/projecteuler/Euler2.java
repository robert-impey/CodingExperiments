package com.robertimpey.springbootexp.projecteuler;

import java.util.LinkedList;
import java.util.List;

public class Euler2 {
    public static void main(String[] args) {
        List<Integer> fibonacciNumbers = new LinkedList<>();

        int previousFibonacciNumber = 1;
        int currentFibonacciNumber = 1;
        int max = 4 * (int) Math.pow(10, 6);
        fibonacciNumbers.add(previousFibonacciNumber);
        fibonacciNumbers.add(currentFibonacciNumber);

        while (currentFibonacciNumber <= max) {
            int temp = currentFibonacciNumber;
            currentFibonacciNumber += previousFibonacciNumber;
            previousFibonacciNumber = temp;

            fibonacciNumbers.add(currentFibonacciNumber);
        }

        int sum = 0;
        for (Integer fibonacciNumber : fibonacciNumbers) {
            if (fibonacciNumber % 2 == 0) {
                sum += fibonacciNumber;
            }
        }

        System.out.println(sum);
    }
}
