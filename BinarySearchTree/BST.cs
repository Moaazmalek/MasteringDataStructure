 
namespace BinarySearchTree
{
    public class Node
    {
        public int Value { get; set; }
        public Node? Right { get; set; }
        public Node? Left { get; set; }
        public Node(int value) => Value = value;
    }
    public class BST
    {
        private Node? _root;
        public bool IsEmpty => _root is null; 

        public void Insert(int value)
        {
            _root = Insert(_root, value); 
        }
        private static Node Insert(Node? node, int value)
        {
            if (node is null) return new Node(value);
            
            if(value < node.Value)
            {
                node.Left = Insert(node.Left, value);
            }else
            {
                node.Right = Insert(node.Right, value);
            }
            return node; 
        }
        public bool Search(int value)
        {
            Node? current = _root;
            while(current != null)
            {
                if (current.Value == value) return true;
                current = value < current.Value ? current.Left : current.Right;
            }
            return false;
        }
        public void PreorderTraversal()
        {
            Preorder(_root);
        }
        private static void Preorder(Node? node)
        {
            if (node is null) return;
            Console.WriteLine(node.Value);
            Preorder(node.Left);
            Preorder(node.Right);
        }
        public void InorderTraversal()
        {
            Inorder(_root);
        }
        private static void Inorder(Node? node)
        {
            if (node is null) return;
            Inorder(node.Left);
            Console.WriteLine(node.Value);
            Inorder(node.Right);
        }
        public void PostorderTraversal()
        {
            Postorder(_root);
        }

        private static void Postorder(Node? node)
        {
            if (node is null)
                return;

            Postorder(node.Left);
            Postorder(node.Right);
            Console.WriteLine(node.Value);
        }

        public void Delete(int value)
        {
            _root = Delete(_root, value);
        }
        private Node? Delete(Node? node, int value)
        {
            if (node == null)
                return null;

            if (value < node.Value)
            {
                node.Left = Delete(node.Left, value);
            }
            else if (value > node.Value)
            {
                node.Right = Delete(node.Right, value);
            }
            else
            {
                // Case 1: no children
                if (node.Left == null && node.Right == null)
                    return null;

                // Case 2: one child
                if (node.Left == null)
                    return node.Right;

                if (node.Right == null)
                    return node.Left;

                // Case 3: two children
                Node successor = FindMin(node.Right);

                node.Value = successor.Value;

                node.Right = Delete(node.Right, successor.Value);
            }

            return node;
        }
        private Node FindMin(Node node) {
            while (node.Left != null)
                node = node.Left;
            return node;
        }
    }
}
