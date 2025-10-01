namespace Proj_Biblioteca
{
    public class Livro
    {
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public int AnoPublicacao { get; set; }
        
        public Livro(string titulo, string autor, int anoPublicacao)
        {
            Titulo = titulo;
            Autor = autor;
            AnoPublicacao = anoPublicacao;
        }
        public override string ToString()
        {
            return $"{Titulo} by {Autor}, Published in {AnoPublicacao}";
        }

        public virtual void ExibirInformacoes()
        {
            Console.WriteLine($"Título: {Titulo}");
            Console.WriteLine($"Autor: {Autor}");
            Console.WriteLine($"Ano: {AnoPublicacao}");
            Console.WriteLine();
            Console.WriteLine("Aperte ENTER para continuar...");
            Console.ReadLine();
        }
    }
}
