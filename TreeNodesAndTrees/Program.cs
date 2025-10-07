/* Design a class TreeNode and Tree
 */

public class TreeNode
{
    public int Value { get; set; }
    public TreeNode Parent { get; set; }
    public List<TreeNode> Children { get; set; }
    public TreeNode(int value)
    {
        Value = value;
        Children = new List<TreeNode>();
    }

    public bool IsLeaf()
    {
        return Children.Count == 0;
    }

    public void AddChild(TreeNode child)
    {
        child.Parent = this;
        Children.Add(child);
    }

    public List<TreeNode> GetSiblings()
    {
        var siblings = new List<TreeNode>();
        if (Parent != null)
        {
            foreach (var sibling in Parent.Children)
            {
                if (sibling != this)
                    siblings.Add(sibling);
            }
        }
        return siblings;
    }
}

public class Tree
{
    public TreeNode Root { get; set; }
    public Tree(TreeNode root)
    {
        Root = root;
    }

    
}

class Program
{
    static void Main()
    {
        TreeNode root = new TreeNode(100);
        TreeNode n50 = new TreeNode(50);
        TreeNode n1 = new TreeNode(1);
        TreeNode n150 = new TreeNode(150);

        root.AddChild(n50);
        root.AddChild(n1);
        root.AddChild(n150);

        n50.AddChild(new TreeNode(12));
        n1.AddChild(new TreeNode(70));
        n1.AddChild(new TreeNode(61));
        n150.AddChild(new TreeNode(30));
        n150.AddChild(new TreeNode(5));
        n150.AddChild(new TreeNode(11));

        Tree tree = new Tree(root);

        
    }
}