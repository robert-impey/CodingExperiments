package com.robertimpey.springbootexp.farmyardpolymorphism;

public class Dog implements Animal {
    @Override
    public String speak() {
        return "Woof!";
    }
}
