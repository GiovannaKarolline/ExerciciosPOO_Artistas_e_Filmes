using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExerciciosPOO2.Exercicio.Filmes
{
    internal class Filme
    {
        private List<Filme> filmes = new List<Filme>();
        public string Titulo { get; set; }
        public string Genero { get; set; }
        public int DuracaoMinutos { get; set; }
        public List<Artista> Elenco = new List<Artista>();

        public Filme(string titulo, string genero, int duracaoMinutos, List<Artista> elenco)
        {
            this.Titulo = titulo;
            this.Genero = genero;
            this.Elenco = elenco;
            this.DuracaoMinutos = duracaoMinutos;

            foreach (Artista artista in elenco) 
            {
                artista.AdicionarFilme(this);
            }

            filmes.Add(this);
        }

        public void AdicionarAoElenco(List<Artista> artistas)
        {
            Elenco.AddRange(artistas);

            foreach(Artista artista in Elenco)
            {
                artista.AdicionarFilme(this);
            }
        }

        public void AdicionarAoElenco(Artista artista)
        {
            Elenco.Add(artista);
            artista.AdicionarFilme(this);
        }
    }
}
