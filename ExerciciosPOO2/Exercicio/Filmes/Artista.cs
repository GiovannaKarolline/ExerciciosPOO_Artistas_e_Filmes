using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExerciciosPOO2.Exercicio.Filmes
{
    internal class Artista
    {
        public string Nome { get; set; }
        public string Sobrenome { get; set; }
        private List<Filme> filmes = new List<Filme>();

        public Artista(string nome, string sobrenome) {
            this.Nome = nome;
            this.Sobrenome = sobrenome;
        }

        public void AdicionarFilme(Filme filme)
        {
            filmes.Add(filme);
        }

        public void ListarFilmes()
        {
            if (filmes.Count == 0) {
                Console.WriteLine("Nenhum.");
            }

            foreach (Filme filme in filmes)
            {
                Console.WriteLine(filme.Titulo);
            }
        }
    }
}
