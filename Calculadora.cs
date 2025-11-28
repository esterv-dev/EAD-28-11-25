using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EAD_28_11_CLASSES
{
    public class Calculadora
    {
        public int A { get; set; }
        public int B { get; set; }

        public int Somar()
        {
            int soma = A + B;
            return soma;

        }

        public int Subtrair()
        {
            int subtrair = A - B;
            return subtrair;
        }

        public int Multiplicar()
        {
            int multiplicar = A * B;
            return multiplicar;
        }

        public int Dividir()
        {
            int dividir = A /B;
            return dividir;
        }
    }
}