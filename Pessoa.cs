using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_O_O
{
    public class Pessoa
    {
        public string? Nome { get; set; }
        public int Idade { get; set; }

        public Pessoa(string nome, int idade)
        {
            Nome = nome;
            Idade = idade;
        }

        public void Envelhecer(int anos)
        {
            Idade += anos;
            Console.WriteLine($"{Nome} envelheceu {anos} ano(s) e agora tem {Idade} anos.");
        }
    }
}

