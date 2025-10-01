
namespace Proj_Biblioteca
{
    public class Biblioteca
    {
        private List<Livro> _livros;
        private List<Usuario> _usuarios;

        public Biblioteca()
        {
            // Inicializa a lista de livros vazia
            _livros = new List<Livro>();
            _usuarios = new List<Usuario>();
        }

        public void AdicionarLivro(Livro livro)
        {
            _livros.Add(livro);
            Console.WriteLine($"Livro '{livro.Titulo}' cadastrado com sucesso!");
            Console.WriteLine("Tecle ENTER para continuar");
            Console.ReadLine();
        }

        public bool EmprestarLivro(string titulo, Usuario usuario)
        {
            foreach (var livro in _livros)
            {
                if (livro is LivroFisico livroFisico && livroFisico.Titulo == titulo)
                {
                    if (livroFisico.Disponivel)
                    {
                        livroFisico.Disponivel = false;
                        usuario.LivrosEmprestados.Add(livroFisico);
                        Console.WriteLine($"Livro '{livroFisico.Titulo}' emprestado para {usuario.Nome} com sucesso!");
                        Console.WriteLine("Tecle ENTER para continuar");
                        Console.ReadLine();
                        return true;
                    }
                    else
                    {
                        Console.WriteLine($"Livro '{livroFisico.Titulo}' não está disponível para empréstimo.");
                        Console.WriteLine("Tecle ENTER para continuar");
                        Console.ReadLine();
                        return false;
                    }
                }
            }
            Console.WriteLine($"Livro com Título {titulo} não encontrado ou não é físico.");
            Console.WriteLine("Tecle ENTER para continuar");
            Console.ReadLine();
            return false;
        }

        public bool DevolverLivro(string titulo, Usuario usuario)
        {
            foreach (var livro in _livros)
            {
                if (livro is LivroFisico livroFisico && livroFisico.Titulo == titulo)
                {
                    if (usuario.LivrosEmprestados.Contains(livroFisico))
                    {
                        livroFisico.Disponivel = true;
                        usuario.LivrosEmprestados.Remove(livroFisico);
                        Console.WriteLine($"Livro '{livroFisico.Titulo}' devolvido por {usuario.Nome} com sucesso!");
                        Console.WriteLine("Tecle ENTER para continuar");
                        Console.ReadLine();
                        return true;
                    }
                    else
                    {
                        Console.WriteLine($"Usuário {usuario.Nome} não possui este livro emprestado.");
                        Console.WriteLine("Tecle ENTER para continuar");
                        Console.ReadLine();
                        return false;
                    }
                }
            }
            Console.WriteLine($"Livro com Título {titulo} não encontrado.");
            Console.WriteLine("Tecle ENTER para continuar");
            Console.ReadLine();
            return false;
        }

        public void ListarLivros()
        {
            Console.WriteLine("\n=== CATÁLOGO DE LIVROS ===");
            foreach (Livro livro in _livros)
            {
                livro.ExibirInformacoes();
            }
        }

        public void CadastrarUsuario(Usuario usuario)
        {
            _usuarios.Add(usuario);
            Console.WriteLine($"Usuário '{usuario.Nome}' cadastrado com sucesso!");
            Console.WriteLine("Tecle ENTER para continuar");
            Console.ReadLine();
        }

        public void ListarUsuarios()
        {
            Console.WriteLine("\n=== USUÁRIOS CADASTRADOS ===");
            foreach (var usuario in _usuarios)
            {
                usuario.ExibirInformacoes();
            }
        }

        public Usuario ObterUsuarioPorNome(string? nomeUsuarioEmprestimo)
        {
            return _usuarios.FirstOrDefault(u => u.Nome.Equals(nomeUsuarioEmprestimo, StringComparison.OrdinalIgnoreCase));
        }
    }
}
