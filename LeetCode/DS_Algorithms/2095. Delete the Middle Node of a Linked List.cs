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
    public ListNode DeleteMiddle(ListNode head) {
        ListNode slowPtr = head, fastPtr = head, beforeMid = head;
        while(fastPtr != null && fastPtr.next != null){
            beforeMid = slowPtr;
            slowPtr = slowPtr.next;
            fastPtr = fastPtr.next.next;
        }
        // Now slowPtr is pointing at the middle node
        beforeMid.next = slowPtr.next;
        slowPtr.next = null;
        return slowPtr != head ? head : null;
    }
}