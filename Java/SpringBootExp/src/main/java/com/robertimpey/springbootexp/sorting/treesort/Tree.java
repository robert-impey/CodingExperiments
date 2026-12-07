package com.robertimpey.springbootexp.sorting.treesort;

import java.util.ArrayList;
import java.util.List;

public class Tree {

    private final int value;
    private Tree left;
    private Tree right;

    public Tree(int value) {
        this.value = value;
    }

    public void add(int other) {
        if (value > other) {
            if (left == null) {
                left = new Tree(other);
            } else {
                left.add(other);
            }
        } else if (right == null) {
            right = new Tree(other);
        } else {
            right.add(other);
        }
    }

    public List<Integer> traverse() {
        List<Integer> collectedValues = new ArrayList<>();

        if (left != null) {
            collectedValues.addAll(left.traverse());
        }

        collectedValues.add(value);

        if (right != null) {
            collectedValues.addAll(right.traverse());
        }

        return collectedValues;
    }
}
