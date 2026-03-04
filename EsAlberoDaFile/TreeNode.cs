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

        public void StampaAlbero()
        {
            Console.WriteLine(Value);

            for (int i = 0; i < Nodi.Count; i++)
            {
                bool ultimo = (i == Nodi.Count - 1);
                Nodi[i].StampaFiglio("", ultimo);
            }
        }

        private void StampaFiglio(string prefisso, bool ultimo)
        {
            Console.Write(prefisso);

            if (ultimo)
                Console.Write("└── ");
            else
                Console.Write("├── ");

            Console.WriteLine(Value);

            for (int i = 0; i < Nodi.Count; i++)
            {
                bool ultimoFiglio = (i == Nodi.Count - 1);

                string nuovoPrefisso;

                if (ultimo)
                    nuovoPrefisso = prefisso + "    ";
                else
                    nuovoPrefisso = prefisso + "│   ";

                Nodi[i].StampaFiglio(nuovoPrefisso, ultimoFiglio);
            }
        }
    }
}
