using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_O_O
{
    public class ContaGenericaEncapsulada
    {
        private string Banco { get; set; }
        private int Agencia { get; set; }
        private int Conta { get; set; }
        private decimal Saldo { get; set; }

        private ContaGenericaEncapsulada(string banco, int agencia, int conta, decimal saldo)
        {
            Banco = banco;
            Agencia = agencia;
            Conta = conta;
            Saldo = saldo;
        }

        private decimal Depositar(int valor)
        {
            if (valor > 0)
            {
                Saldo += valor;
            }
            return Saldo;
        }

        private decimal Sacar(int valor)
        {
            if (valor > 0)
            {
                Saldo -= valor;
            }
            return Saldo;
        }


    }
}
