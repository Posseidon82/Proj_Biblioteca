namespace Proj_Biblioteca
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Biblioteca biblioteca = new Biblioteca();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Sistema de Biblioteca ===");
                Console.WriteLine("1. Cadastrar Livro");
                Console.WriteLine("2. Emprestar Livro");
                Console.WriteLine("3. Devolver Livro");
                Console.WriteLine("4. Listar Livros");
                Console.WriteLine("5. Cadastrar Usuário");
                Console.WriteLine("6. Listar Usuários");
                Console.WriteLine("0. Sair");
                Console.WriteLine();
                Console.Write("Escolha uma opção e aperte ENTER: ");
                string opcao = Console.ReadLine();
                Console.WriteLine();

                switch (opcao)
                {
                    case "1":
                        Console.Write("Título: ");
                        string titulo = Console.ReadLine();
                        Console.Write("Autor: ");
                        string autor = Console.ReadLine();
                        Console.Write("Ano de Publicação: ");
                        int ano = int.Parse(Console.ReadLine());
                        Console.Write("Tipo (1 - Físico, 2 - Digital): ");
                        string tipo = Console.ReadLine();
                        if (tipo == "1")
                        {
                            biblioteca.AdicionarLivro(new LivroFisico(titulo, autor, ano, true));
                        }
                        else if (tipo == "2")
                        {
                            biblioteca.AdicionarLivro(new LivroDigital(titulo, autor, ano));
                        }
                        else
                        {
                            Console.WriteLine("Tipo inválido!");
                            Console.WriteLine("Tecle ENTER para continuar");
                            Console.ReadLine();
                        }
                        break;

                    case "2":
                        Console.Write("Título do Livro: ");
                        string tituloEmprestimo = Console.ReadLine();
                        Console.Write("Nome do Usuário: ");
                        string nomeUsuarioEmprestimo = Console.ReadLine();
                        Usuario usuarioEmprestimo = biblioteca.ObterUsuarioPorNome(nomeUsuarioEmprestimo);
                        if (usuarioEmprestimo != null)
                        {
                            biblioteca.EmprestarLivro(tituloEmprestimo, usuarioEmprestimo);
                        }
                        else
                        {
                            Console.WriteLine("Usuário não encontrado!");
                            Console.WriteLine("Tecle ENTER para continuar");
                            Console.ReadLine();
                        }
                        break;

                    case "3":
                        Console.Write("Título do Livro: ");
                        string tituloDevolucao = Console.ReadLine();
                        Console.Write("Nome do Usuário: ");
                        string nomeUsuarioDevolucao = Console.ReadLine();
                        Usuario usuarioDevolucao = biblioteca.ObterUsuarioPorNome(nomeUsuarioDevolucao);
                        if (usuarioDevolucao != null)
                        {
                            biblioteca.DevolverLivro(tituloDevolucao, usuarioDevolucao);
                        }
                        else
                        {
                            Console.WriteLine("Usuário não encontrado!");
                            Console.WriteLine("Tecle ENTER para continuar");
                            Console.ReadLine();
                        }
                        break;

                    case "4":
                        biblioteca.ListarLivros();
                        break;

                    case "5":
                        Console.Write("Nome do Usuário: ");
                        string nomeUsuario = Console.ReadLine();

                        biblioteca.CadastrarUsuario(new Usuario(nomeUsuario) { LivrosEmprestados = new List<LivroFisico>() });
                        break;

                    case "6":
                        biblioteca.ListarUsuarios();
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Opção inválida!");
                        Console.WriteLine("Tecle ENTER para continuar");
                        Console.ReadLine();
                        break;
                }
            }
        }
    }
}
