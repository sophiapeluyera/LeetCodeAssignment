namespace LeetCodeAssignment;

public class Solution
{
    public IList<int> PostorderTraversal(TreeNode root)
    {
        List<int> result = new List<int>();
        Traverse(root, result);
        return result;
    }

    private void Traverse(TreeNode node, List<int> result)
    {
        if (node == null)
            return;

        Traverse(node.left, result);   
        Traverse(node.right, result);  
        result.Add(node.val);          
        
    }
}
