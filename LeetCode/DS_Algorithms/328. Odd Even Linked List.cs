/**
 * Definition for singly-linked list.
 * public class ListNode {
 *     public int val;
 *     public ListNode next;
 *     public ListNode(int val=0, ListNode next=null) {
 *         this.val = val;
 *         this.next = next;
 *     }
 * }
 */
public class Solution {
    public ListNode OddEvenList(ListNode head) {
        ListNode oddNode = head, evenNode = head != null ? head.next : head;
        ListNode firstEvenNode = head != null ? head.next : head;
        while(evenNode != null && evenNode.next != null){   // 1 -> 2 -> 3 -> 4 -> 5
            ListNode nextOddNode = evenNode.next;
            ListNode nextEvenNode = nextOddNode.next;
            oddNode.next = nextOddNode;                     // 1 -> 3 -> 4
            evenNode.next = nextEvenNode;                   // 2 -> 4 -> 5
            nextOddNode.next = firstEvenNode;               // 1 -> 3 -> 2 -> 4 -> 5
            // Move the two node pointers to next odd and even nodes
            oddNode = oddNode.next;                         // oddNode -> 3
            evenNode = evenNode.next;                       // evenNode -> 4
        }

        return head;
    }
}