using ExerciciosPOO2.Exercicio.Filmes;

Artista artista1 = new Artista("Gabriella", "Santos");
Artista artista2 = new Artista("Marcos", "Nunes");

Filme filme = new Filme("O Primeiro Filme", "suspense", 150, new List<Artista>() { artista1 });

Console.WriteLine($"Filmes em que {artista1.Nome} atuou:");
artista1.ListarFilmes();

Console.WriteLine($"Filmes em que {artista2.Nome} atuou:");
artista2.ListarFilmes();

Console.WriteLine($"Filmes em que {artista2.Nome} atuou:");
filme.AdicionarAoElenco(artista2);

artista2.ListarFilmes();

