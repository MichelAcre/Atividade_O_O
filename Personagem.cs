using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_O_O
{
    internal class Personagem
    {
        private string Nome { get; set; }
        private string Categoria { get; set; }
        private int Nivel { get; set; }
        private int Forca { get; set; }
        private int Agilidade { get; set; }
        private int Inteligencia { get; set; }
        private int Vida { get; set; }

        private Personagem(string nome, string categoria, int nivel, int forca, int agilidade, int inteligencia, int vida)
        {
            Nome = nome;
            Categoria = categoria;
            Nivel = nivel;
            Forca = forca;
            Agilidade = agilidade;
            Inteligencia = inteligencia;
            Vida = vida;
        }

    }
}
