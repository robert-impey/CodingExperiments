package com.robertimpey.springbootexp.farmyardpolymorphism;

import java.util.LinkedList;
import java.util.List;
import java.util.concurrent.Callable;

import picocli.CommandLine.Command;

@Command(name = "farmyard-polymorphism", mixinStandardHelpOptions = true,
        description = "Demonstrate switch-based and polymorphic animal behavior")
public class FarmyardPolymorphismCommand implements Callable<Integer> {
    @Override
    public Integer call() {
        System.out.println("Doing it with a switch statement.");
        SwitchableAnimal aDog = new SwitchableAnimal("dog");
        SwitchableAnimal aCat = new SwitchableAnimal("cat");

        try {
            System.out.println(aDog.speak());
            System.out.println(aCat.speak());
        } catch (Exception e) {
            System.err.println(e.getMessage());
        }

        System.out.println("With polymorphism.");
        List<Animal> animals = new LinkedList<>();
        animals.add(new Cat());
        animals.add(new Dog());

        for (Animal animal : animals) {
            System.out.println(animal.speak());
        }

        return 0;
    }
}
