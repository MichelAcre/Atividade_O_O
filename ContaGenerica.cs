using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_O_O
{
    public class ContaGenerica
    {
        public string Banco { get; set; }
        public int Agencia { get; set; }
        public int Conta { get; set; }
        public decimal Saldo { get; set; }

        public ContaGenerica(string banco, int agencia, int conta, decimal saldo)
        {
            Banco = banco;
            Agencia = agencia;
            Conta = conta;
            Saldo = saldo;
        }

        public decimal Depositar(int valor)
        {
            if (valor > 0)
            {
                Saldo += valor;
            }
            return Saldo;
        }

        public decimal Sacar(int valor)
        {
            if (valor > 0)
            {
                Saldo -= valor;
            }
            return Saldo;
        }


    }
}
