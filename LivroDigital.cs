using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proj_Biblioteca
{
    public class LivroDigital : Livro
    {
        public LivroDigital(string titulo, string autor, int anoPublicacao) : base(titulo, autor, anoPublicacao)
        {
        }
    }
}
