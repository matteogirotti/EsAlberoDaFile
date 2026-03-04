using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsAlberoDaFile
{
    public class TreeNode<T>
    {
        public T Value { get; set; }
        public List<TreeNode<T>> Nodi { get; set; }

        public TreeNode(T value)
        {
            Value = value;
            Nodi = new();
        }

        public void AggiungiFigli(TreeNode<T> figlio)
        {
            Nodi.Add(figlio);
        }

        public void StampaLivelli()
        {
            Queue<TreeNode<T>> queue = new Queue<TreeNode<T>>();
            queue.Enqueue(this);

            int livello = 1;

            while (queue.Count > 0)
            {
                int levelSize = queue.Count;

                Console.WriteLine("Livello " + livello + ": ");

                for (int i = 0; i < levelSize; i++)
                {
                    TreeNode<T> current = queue.Dequeue();
                    Console.Write(current.Value + " ");

                    foreach (TreeNode<T> child in current.Nodi)
                    {
                        queue.Enqueue(child);
                    }
                }

                Console.WriteLine();
                livello++;
            }
        }
    }
}
