namespace LeetCodeAssignment;

public class Solution
{
    public IList<int> RightSideView(TreeNode root)
    {
        List<int> result = new List<int>();
        if (root == null) return result;

        Queue<TreeNode> queue = new Queue<TreeNode>();
        queue.Enqueue(root);

        while (queue.Count > 0)
        {
            int levelSize = queue.Count;
            TreeNode rightmost = null;

            for (int i = 0; i < levelSize; i++)
            {
                TreeNode node = queue.Dequeue();
                rightmost = node;

                if (node.left != null)
                    queue.Enqueue(node.left);

                if (node.right != null)
                    queue.Enqueue(node.right);
            }

            result.Add(rightmost.val);
        }

        return result;
    }
}
