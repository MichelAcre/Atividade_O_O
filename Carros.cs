using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_O_O
{
    internal class Carros
    {
        public string? Marca { get; set; }
        public string? Modelo { get; set; }
        public int Velocidade { get; set; }
        public int Acelerar(int velocidade)
        {
            if (velocidade > 0)
            {
                Velocidade += velocidade;
            }
            return Velocidade;
        }

        public int Desacelerar(int velocidade)
        {
            Velocidade -= velocidade;
            if (velocidade < 0)
            {
                velocidade = 0;
            }
            return Velocidade;
        }
    }
}
