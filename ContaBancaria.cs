using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EAD_28_11_CLASSES
{
    public class ContaBancaria
    {
        public string NumeroConta { get; set; }
        public double Saldo { get; set; }

        public void Sacar(double sacar)
        {
            double resultados = Saldo - sacar;
            Console.WriteLine("Saldo Atual " + resultados);
        }

        public void Deposito(double deposito)
        {
            double resultadod = Saldo + deposito;
            Console.WriteLine("Saldo Atual " + resultadod);
        }

        public void ExibirSaldo()
        {
            Console.WriteLine("Saldo: " + Saldo);
        }
    }
}