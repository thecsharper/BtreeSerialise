var solution = new Solution();

// Create test tree: root -> left -> left.left, right
var node = new Node("root",
    new Node("left", new Node("left.left")),
    new Node("right"));

// Serialize and deserialize
string serialized = solution.Serialize(node);
Console.WriteLine($"Serialized: {serialized}"); // Expected: "root,left,left.left,,,right,,,"

Node deserialized = solution.Deserialize(serialized);
Console.WriteLine($"Deserialized left.left.val: {deserialized.left.left.val}"); // Expected: "left.left"

// Verify the assertion
if (deserialized != null && deserialized.left != null && deserialized.left.left != null)
{
    bool testPassed = deserialized.left.left.val == "left.left";
    Console.WriteLine($"Test passed: {testPassed}"); // Should print true
}

public class Node
{
    public string val;
    public Node left;
    public Node right;
    public Node(string val = "", Node? left = null, Node? right = null)
    {
        this.val = val;
        this.left = left!;
        this.right = right!;
    }
}

public class Solution
{
    public string Serialize(Node root)
    {
        if (root == null) return "";
        var result = new List<string>();
        SerializeHelper(root, result);
        return string.Join(",", result);
    }

    private void SerializeHelper(Node node, List<string> result)
    {
        if (node == null)
        {
            result.Add("");
            return;
        }
        result.Add(node.val);
        SerializeHelper(node.left, result);
        SerializeHelper(node.right, result);
    }

    public Node Deserialize(string data)
    {
        if (string.IsNullOrEmpty(data)) return null;
        var nodes = data.Split(',').ToList();
        int index = 0;
        return DeserializeHelper(ref index, nodes);
    }

    private Node DeserializeHelper(ref int index, List<string> nodes)
    {
        if (index >= nodes.Count || string.IsNullOrEmpty(nodes[index]))
        {
            index++;
            return null;
        }

        var node = new Node(nodes[index]);
        index++;
        node.left = DeserializeHelper(ref index, nodes);
        node.right = DeserializeHelper(ref index, nodes);
        return node;
    }
}