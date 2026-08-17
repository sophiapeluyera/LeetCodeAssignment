namespace LeetCodeAssignment;

public class Solution
{
    public ListNode DeleteDuplicates(ListNode head)
    {
        if (head == null)
            return head;

        ListNode current = head;

        while (current != null && current.next != null)
        {
            if (current.val == current.next.val)
            {
                // Skip the duplicate node
                current.next = current.next.next;
            }
            else
            {
                // Move to the next distinct value
                current = current.next;
            }
        }

        return head;
    }
}
