package com.robertimpey.springbootexp.farmyardpolymorphism;

public class SwitchableAnimal {
    private final String species;

    public SwitchableAnimal(String species) {
        this.species = species;
    }

    public String speak() throws Exception {
        switch (species) {
            case "dog" -> {
                return "Woof!";
            }
            case "cat" -> {
                return "Meow!";
            }
            default -> throw new Exception("I'm not sure what I am!");
        }
    }
}
