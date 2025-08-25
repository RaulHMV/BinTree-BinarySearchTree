using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BinTree
{
    public class BinaryTree
    {
        public Node Root { get; set; }

        public BinaryTree()
        {
            Root = null;
        }

        public void Insert(int data)
        {
            Root = InsertRec(Root, data);
        }

        private Node InsertRec(Node current, int data)
        {
            if (current == null)
                return new Node(data);

            if (data < current.Data)
                current.Left = InsertRec(current.Left, data);
            else
                current.Right = InsertRec(current.Right, data);

            return current;
        }

        public bool Search(int data)
        {
            return SearchRec(Root, data);
        }

        private bool SearchRec(Node current, int data)
        {
            if (current == null)
                return false;

            if (current.Data == data)
                return true;

            return data < current.Data ? SearchRec(current.Left, data) : SearchRec(current.Right, data);
        }

        public void Delete(int data)
        {
            Root = DeleteRec(Root, data);
        }

        private Node DeleteRec(Node current, int data)
        {
            if (current == null)
                return null;

            if (data < current.Data)
                current.Left = DeleteRec(current.Left, data);
            else if (data > current.Data)
                current.Right = DeleteRec(current.Right, data);
            else
            {
                if (current.Left == null)
                    return current.Right;
                else if (current.Right == null)
                    return current.Left;

                current.Data = MinValue(current.Right);
                current.Right = DeleteRec(current.Right, current.Data);
            }
            return current;
        }

        private int MinValue(Node node)
        {
            int minValue = node.Data;
            while (node.Left != null)
            {
                minValue = node.Left.Data;
                node = node.Left;
            }
            return minValue;
        }
        public void InorderTraversal()
        {
            InorderRec(Root);
            Console.WriteLine();
        }

        private void InorderRec(Node current)
        {
            if (current != null)
            {
                InorderRec(current.Left);
                Console.Write(current.Data + " ");
                InorderRec(current.Right);
            }
        }
    }
}
