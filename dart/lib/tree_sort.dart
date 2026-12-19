class Tree {
  final int value;
  Tree? left;
  Tree? right;

  Tree(this.value);

  void add(int other) {
    if (value > other) {
      if (left == null) {
        left = Tree(other);
      } else {
        left!.add(other);
      }
    } else if (right == null) {
      right = Tree(other);
    } else {
      right!.add(other);
    }
  }

  List<int> traverse() {
    final collectedValues = <int>[];
    final stack = <Tree>[];
    Tree? current = this;

    while (current != null || stack.isNotEmpty) {
      while (current != null) {
        stack.add(current);
        current = current.left;
      }

      current = stack.removeLast();
      collectedValues.add(current!.value);
      current = current.right;
    }

    return collectedValues;
  }
}

class TreeSorter {
  List<int> sort(List<int>? unsorted) {
    if (unsorted == null) {
      throw ArgumentError.value(unsorted, 'unsorted', 'Input must not be null');
    }

    if (unsorted.length < 2) {
      return List<int>.from(unsorted);
    }

    final tree = Tree(unsorted.first);
    for (final value in unsorted.skip(1)) {
      tree.add(value);
    }

    return tree.traverse();
  }
}
