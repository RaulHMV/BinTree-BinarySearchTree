using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BinTree
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BinaryTree tree = new BinaryTree();
            tree.Insert(50);
            tree.Insert(30);
            tree.Insert(70);
            tree.Insert(20);
            tree.Insert(40);
            tree.Insert(60);
            tree.Insert(80);

            Console.WriteLine("Inorder traversal of the given tree:");
            tree.InorderTraversal();

            Console.WriteLine("\nSearch 40: " + (tree.Search(40) ? "Found" : "Not Found"));
            Console.WriteLine("Search 90: " + (tree.Search(90) ? "Found" : "Not Found"));

            Console.WriteLine("\nDeleting 40");
            tree.Delete(40);
            Console.WriteLine("Inorder traversal after deletion:");
            tree.InorderTraversal();
        }
    }
}

