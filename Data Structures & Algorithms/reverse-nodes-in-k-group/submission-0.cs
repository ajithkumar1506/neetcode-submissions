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
    public ListNode ReverseKGroup(ListNode head, int k) {
        ListNode dummy = new ListNode(0, head);
        ListNode groupPrev = dummy;

        while (true) {
            ListNode kGroup = GetKGroup(groupPrev, k);
            if (kGroup == null) {
                break;
            }

            ListNode groupNext = kGroup.next;
            ListNode prev = kGroup.next;
            ListNode curr = groupPrev.next;
            while (curr != groupNext) {
                ListNode temp = curr.next;
                curr.next = prev;
                prev = curr;
                curr= temp;
            }

            ListNode tempNode = groupPrev.next;
            groupPrev.next = kGroup;
            groupPrev = tempNode;
        }

        return dummy.next;
    }

    public ListNode GetKGroup(ListNode curr, int k) {
        while (curr != null && k > 0) {
            curr = curr.next;
            k--;
        }
        return curr;
    }
}
