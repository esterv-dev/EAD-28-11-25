using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EAD_28_11_CLASSES
{
    public class Aluno
    {
        public string Nome { get; set; }
        public double A { get; set; }
        public double B { get; set; }

        public void Media()
        {
            double media = (A+B)/2;
            Console.WriteLine("Aluno(a): "+ Nome +"A média é " + media);
            if (media >= 6)
            {
                Console.WriteLine("O aluno esta aprovado");
            }
            else
            {
                Console.WriteLine("O aluno esta reprovado");
            }
        }
    }
}