namespace Proj_Biblioteca
{
    public class LivroFisico : Livro
    {
        public bool Disponivel { get; set; }

        public LivroFisico(string titulo, string autor, int anoPublicacao, bool disponivel)
            : base(titulo, autor, anoPublicacao)
        {
            Disponivel = disponivel;
        }

        public override void ExibirInformacoes()
        {
            base.ExibirInformacoes();
            Console.WriteLine($"Título: {Titulo}");
            Console.WriteLine($"Disponível: {(Disponivel ? "Sim" : "Não")}");
            Console.WriteLine("Tipo: Físico");
            Console.WriteLine();
            Console.WriteLine("Aperte ENTER para continuar...");
            Console.ReadLine();
        }
    }
}
