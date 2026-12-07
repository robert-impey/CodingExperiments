
package com.robertimpey.springbootexp.sorting.treesort;

import java.util.ArrayList;
import java.util.List;
import java.util.Stack;

public class Tree {
    private final int value;
    private Tree left;
    private Tree right;

    public Tree(int value) {
        this.value = value;
    }

    /** Inserts `other` into the BST.
     * If `value > other`, go left; otherwise, go right.
     */
    public void add(int other) {
        if (value > other) { // smaller -> left side
            if (left == null)
                left = new Tree(other);
            else
                left.add(other);
        } else if (right == null) { // equal or larger and right empty => insert here
            right = new Tree(other);
        } else {
            right.add(other); // otherwise recurse on the right subtree
        }
    }

    /** In‑order traversal returns values in ascending order.
     * Guarantees O(n) time and O(1) auxiliary space (excluding result list).
     */
    public List<Integer> traverse() {
        List<Integer> collectedValues = new ArrayList<>();
        Stack<Tree> stack = new Stack<>();
        Tree current = this;

        while (current != null || !stack.isEmpty()) {
            while (current != null) {
                stack.push(current);
                current = current.left;
            }

            current = stack.pop();
            collectedValues.add(current.value);

            current = current.right;
        }
        return collectedValues;
    }
}
