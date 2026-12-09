 

namespace BTree
{
    public class BTree
    {
        private Node? _root;
        private readonly int _minimumDegree;
        private class Node
        {
            public List<int> Keys { get; } = [];
            public List<Node> Children { get; } = [];

            public bool IsLeaf => Children.Count == 0;
        }
        public BTree(int minimumDegree)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(2, minimumDegree);
            _minimumDegree = minimumDegree;
        }
        public bool Search(int key)
        {
            return Search(_root, key);
        }
        private bool Search(Node? node, int key)
        {
            if (node == null) return false;
            int index = 0;
            while(index< node.Keys.Count && key > node.Keys[index])
            {
                index++;
            }
            //Key found
            if (index < node.Keys.Count && key == node.Keys[index])
                return true;
            //Key not found
            if (node.IsLeaf)
                return false;
            return Search(node.Children[index], key);

        }
        public void Insert(int key)
        {
            // Empty tree
            if(_root==null)
            {
                _root = new Node();
                _root.Keys.Add(key);
                return;
            }
            // Ignore duplicates
            if (Search(key)) return;

            // Root is full
            if(_root.Keys.Count == 2 * _minimumDegree - 1)
            {
                Node newRoot = new();

                newRoot.Children.Add(_root);
                SplitChild(newRoot, 0);
                _root = newRoot;
            }
            InsertNonFull(_root, key);
        }
        private void InsertNonFull(Node node, int key)
        {
            int index = node.Keys.Count - 1;
            // Case 1 : Leaf
            if (node.IsLeaf)
            {
                node.Keys.Add(0);
                while(index >=0 && key < node.Keys[index])
                {
                    node.Keys[index + 1] = node.Keys[index];
                    index--;
                }
                node.Keys[index + 1] = key;
                return;
            }

            while(index >=0 && key < node.Keys[index])
            {
                index--;
            }
            index++;
            // Child is full
            if (node.Children[index].Keys.Count == 2 * _minimumDegree - 1)
            {
                SplitChild(node, index);
                // The promoted key is now at node.keys[index]
                if(key > node.Keys[index])
                {
                    index++;
                }
            }
            InsertNonFull(node.Children[index], key);

        }
        // Split child 
        private void SplitChild(Node parent, int childIndex)
        {
            Node fullChild = parent.Children[childIndex];
            Node newChild = new();

            int middleIndex = _minimumDegree - 1;

            // Middle key moves up to parent
            int middleKey = fullChild.Keys[middleIndex];

            // Move keys after the middle key to the new child
            for (int i = middleIndex + 1; i < fullChild.Keys.Count; i++)
                newChild.Keys.Add(fullChild.Keys[i]);

            // Remove those keys from original child

            fullChild.Keys.RemoveRange(
                middleIndex,
                fullChild.Keys.Count - middleIndex);

            // If internal node, move children too
            if (!fullChild.IsLeaf)
            {
                for(int i = _minimumDegree; i < fullChild.Children.Count; i++)
                {
                    newChild.Children.Add(fullChild.Children[i]);
                }
                fullChild.Children.RemoveRange(_minimumDegree, fullChild.Keys.Count - _minimumDegree);
            }

            // Insert promoted key into parent
            parent.Keys.Insert(childIndex, middleKey);

            // insert new right children
            parent.Children.Insert(childIndex + 1, newChild);

        }

        public void Delete(int key)
        {
            if (_root == null)
                return;
            Delete(_root, key);
            //Route became empty
            if (_root.Keys.Count == 0)
            {
                if (_root.IsLeaf)
                {
                    _root = null;
                }else
                {
                    _root = _root.Children[0];
                }
            }
        }
        private void Delete(Node node, int key)
        {
            int index = FindKey(node, key);
            //case 1: Key exists in this node
            if(index < node.Keys.Count && node.Keys[index] == key)
            {
                //case 1: Leaf
                if (node.IsLeaf)
                {
                    node.Keys.RemoveAt(index);
                    return;
                }
                // case 2: Internal node
                Node leftChild = node.Children[index];
                Node rightChild = node.Children[index + 1];

                // Left child has enough keys
                if(leftChild.Keys.Count >= _minimumDegree)
                {
                    int predecessor = GetPredecessor(leftChild);
                    node.Keys[index] = predecessor;
                    Delete(leftChild, predecessor);
                }
                // Right child has enough keys
                else if (rightChild.Keys.Count >= _minimumDegree)
                {
                    int successor = GetSuccessor(rightChild);
                    node.Keys[index] = successor;
                    Delete(rightChild, successor);
                }
                // Both children have minimum number of keys
                else
                {
                    Merge(node, index);

                    Delete(leftChild, key);
                }

                return;
            }
            //case 2 : key doesn't exist in this node
            if (node.IsLeaf)
            {
                return;
            }
            bool lastChild = index == node.Children.Count - 1;
            Node child = node.Children[index];
            //Child has minimum number of keys
            //we need to make sure it has enough before descending
            if(child.Keys.Count == _minimumDegree - 1)
            {
                // Try borrowing from previous sibling
                if(index >0 && node.Children[index-1].Keys.Count >= _minimumDegree)
                {
                    BorrowFromPrevious(node, index);
                }else if(index < node.Children.Count - 1 && node.Children[index + 1].Keys.Count >= _minimumDegree)
                {
                    BorrowFromNext(node, index);
                }  // Otherwise merge
                else
                {
                    if (!lastChild)
                    {
                        Merge(node, index);
                    }
                    else
                    {
                        Merge(node, index - 1);
                        index--;
                    }
                }
            }
            Delete(node.Children[index], key);
        }
        private int FindKey(Node node, int key)
        {
            int index = 0;
            while (index < node.Keys.Count && node.Keys[index] < key)
                index++;
            return index;
        }
        private int GetPredecessor(Node node)
        {
            while (!node.IsLeaf)
            {
                node = node.Children[^1];
            }
            return node.Keys[^1];
        }
        private int GetSuccessor(Node node)
        {
            while (!node.IsLeaf)
            {
                node = node.Children[0];
            }
            return node.Keys[0];
        }
        private void BorrowFromPrevious(Node parent, int childIndex)
        {
            Node child = parent.Children[childIndex];
            Node sibling = parent.Children[childIndex - 1];
            // Move parent's separator into child
            child.Keys.Insert(0, parent.Keys[childIndex - 1]);
            // Move sibling's largest key into parent
            parent.Keys[childIndex - 1] = sibling.Keys[^1];
            sibling.Keys.RemoveAt(sibling.Keys.Count - 1);
            // Move child pointer if internal
            if (!sibling.IsLeaf)
            {
                child.Children.Insert(
                    0,
                    sibling.Children[^1]);

                sibling.Children.RemoveAt(
                    sibling.Children.Count - 1);
            }
        }
        private void BorrowFromNext(Node parent, int childIndex)
        {
            Node child = parent.Children[childIndex];
            Node sibling = parent.Children[childIndex + 1];

            // Move parent's separator into child
            child.Keys.Add(parent.Keys[childIndex]);

            // Move sibling's smallest key into parent
            parent.Keys[childIndex] = sibling.Keys[0];

            sibling.Keys.RemoveAt(0);

            // Move child pointer if internal
            if (!sibling.IsLeaf)
            {
                child.Children.Add(sibling.Children[0]);

                sibling.Children.RemoveAt(0);
            }
        }

        // =========================================================
        // MERGE
        // =========================================================

        private void Merge(Node parent, int index)
        {
            Node leftChild = parent.Children[index];
            Node rightChild = parent.Children[index + 1];

            // Move separator from parent into left child
            leftChild.Keys.Add(parent.Keys[index]);

            // Move all right child's keys
            leftChild.Keys.AddRange(rightChild.Keys);

            // Move children if internal
            if (!rightChild.IsLeaf)
            {
                leftChild.Children.AddRange(rightChild.Children);
            }

            // Remove separator from parent
            parent.Keys.RemoveAt(index);

            // Remove right child
            parent.Children.RemoveAt(index + 1);
        }
    }
}
