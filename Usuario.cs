namespace Proj_Biblioteca
{
    public class Usuario
    {
        public string Nome { get; set; }
        public required List<LivroFisico> LivrosEmprestados { get; set; }
        public Usuario(string? nome)
        {
            Nome = nome ?? "Usuário sem nome";
            LivrosEmprestados = new List<LivroFisico>();
        }

        public void ExibirInformacoes()
        {
                Console.WriteLine($"Usuário: {Nome}");
                Console.WriteLine($"Livros emprestados: {LivrosEmprestados.Count}");
                Console.WriteLine();
                Console.WriteLine("Aperte ENTER para continuar...");
                Console.ReadLine();
        }
    }
}

