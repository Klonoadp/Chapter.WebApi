using Chapter.WebApi.Contexts;
using Chapter.WebApi.Models;
using System.Collections.Generic;
using System.Linq;

namespace Chapter.WebApi.Repositories
{
    public class LivroRepository
    {
        // Possui acesso aos dados
        private readonly ChapterContext _context;

        // Somente um data context na memória da aplicação na requisição,
        // evitar usar o new

        // Para o repository existir, precisa do contexto, a aplicação cria
        // e configura no startup
        public LivroRepository(ChapterContext context)
        {
            _context = context;
        }

        // Retorna a lista de livros
        public List<Livro> Listar()
        {
            // SELECT Id, Titulo, QuantidadePaginas, Disponivel FROM Livros;
            return _context.Livros.ToList();
        }

        // Cadastrar um livro no banco de dados
        public void Cadastrar(Livro livro)
        {
            // INSERT INTO Livros VALUES ([Titulo], [QuantidadePaginas], [Disponivel]);

            // Adiciona o novo livro
            _context.Livros.Add(livro);

            // Salva (persiste) as informações para serem gravadas no banco de dados
            _context.SaveChanges();
        }

        // Busca as informações de um livro por id
        public Livro? BuscarPorId(int id)
        {
            // SELECT Id, Titulo, QuantidadePaginas, Disponivel
            // FROM Livros WHERE Id = $idRecebido;

            return _context.Livros.Find(id);
        }
        // Atualizar as informações de um livro, a partir da busca de livro por id
        // Atualizar as informações de um livro
        public bool Atualizar(int id, Livro livro)
        {
            // Busca o livro pelo ID
            Livro? livroBuscado = _context.Livros.Find(id);

            // Verifica se o livro existe
            if (livroBuscado == null)
            {
                return false;
            }

            // Atualiza as informações
            livroBuscado.Titulo = livro.Titulo;
            livroBuscado.QuantidadePaginas = livro.QuantidadePaginas;
            livroBuscado.Disponivel = livro.Disponivel;

            // Atualiza o livro
            _context.Livros.Update(livroBuscado);

            // Salva as alterações
            _context.SaveChanges();

            return true;
        }

        /// <summary>
        /// Deleta um livro existente a partir do ID.
        /// </summary>
        /// <param name="id">ID do livro que será deletado</param>
        public bool Deletar(int id)
        {
            // Busca o livro pelo ID
            Livro? livroBuscado = _context.Livros.Find(id);

            // Verifica se o livro existe
            if (livroBuscado == null)
            {
                return false;
            }

            // Remove o livro encontrado
            _context.Livros.Remove(livroBuscado);

            // Salva as alterações
            _context.SaveChanges();

            return true;
        }
    }
}


