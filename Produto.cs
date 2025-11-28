using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EAD_28_11_CLASSES
{
    public class Produto
    {
        public string Nome { get; set; }
        public double Preco { get; set; }
        public int Quantidade { get; set; }

        public void Total()
        {
            double total = Quantidade*Preco;
            Console.WriteLine($"Produto {Nome} Quantidade {Quantidade} Valor Total R$: {total}", total);
        }
    }
}