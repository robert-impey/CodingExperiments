package com.robertimpey.springbootexp.farmyardpolymorphism;

public class Cat implements Animal {
    @Override
    public String speak() {
        return "Meow!";
    }
}
