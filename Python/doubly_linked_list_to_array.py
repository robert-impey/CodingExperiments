# See https://leetcode.com/problems/convert-doubly-linked-list-to-array-i/


# Definition for a Node.
class Node:
    def __init__(self, val, prev=None, next=None):
        self.val = val
        self.prev = prev
        self.next = next


class Solution:
    def toArray(self, root: Node | None) -> list[int]:
        answer = []

        current = root
        while current:
            answer.append(current.val)
            current = current.next

        return answer
