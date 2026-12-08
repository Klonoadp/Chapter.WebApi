using Chapter.WebApi.Contexts;
using Chapter.WebApi.Models;
using System.Linq;

namespace Chapter.WebApi.Repositories
{
    public class UsuarioRepository
    {
        // Possui acesso aos dados
        private readonly ChapterContext _context;

        // Para o repositório existir, precisa do contexto.
        // A aplicação cria e configura o contexto.
        public UsuarioRepository(ChapterContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Valida o usuário
        /// </summary>
        /// <param name="email">E-mail do usuário</param>
        /// <param name="senha">Senha do usuário</param>
        /// <returns>Um objeto do tipo Usuario que foi buscado</returns>
        public Usuario? Login(string email, string senha)
        {
            // SELECT * FROM Usuarios
            // WHERE Email = @email AND Senha = @senha

            // Retorna o usuário encontrado através do e-mail e da senha
            return _context.Usuarios.FirstOrDefault(
                u => u.Email == email && u.Senha == senha
            );
        }
    }
}