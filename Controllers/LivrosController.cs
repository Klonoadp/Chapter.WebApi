using Chapter.WebApi.Models;
using Chapter.WebApi.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Chapter.WebApi.Controllers
{
    /// <summary>
    /// Controller responsável pelos endpoints (URLs) referentes aos livros
    /// </summary>

    // Define que o tipo de resposta da API será no formato JSON
    [Produces("application/json")]

    // Define que a rota de uma requisição será no formato
    // dominio/api/nomeController
    // ex: http://localhost:5000/api/livros
    [Route("api/[controller]")]

    // Atributo para habilitar comportamentos específicos de API,
    // como status e retorno
    [ApiController]

    // ControllerBase - requisições HTTP
    public class LivrosController : ControllerBase
    {
        private readonly LivroRepository _livroRepository;

        public LivrosController(LivroRepository livroRepository)
        {
            _livroRepository = livroRepository;
        }

        // GET /api/livros
        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult Listar()
        {
            // Retorna no corpo da resposta a lista de livros
            // Retorna o status Ok - 200, sucesso
            return Ok(_livroRepository.Listar());
        }

        // POST /api/livros
        [HttpPost]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        // Recebe a informação do livro que deseja salvar do corpo da requisição
        public IActionResult Cadastrar(Livro livro)
        {
            _livroRepository.Cadastrar(livro);

            // O status code para um cadastro pode ser utilizado o 201 ou 200 Ok
            return StatusCode(201);
        }

        // GET /api/livros/{id}
        [HttpGet("{id}")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        // Busca um livro a partir do id passado na requisição
        // api/livros/1
        public IActionResult BuscarPorId(int id)
        {
            // Busca o livro por id no banco
            Livro? livro = _livroRepository.BuscarPorId(id);

            // Se o livro não for encontrado, retorna um status
            // de não encontrado, 404 (NotFound).
            if (livro == null)
            {
                return NotFound();
            }

            // Caso tenha sido encontrado, retorna o status
            // de sucesso com a informação sobre o livro
            return Ok(livro);
        }

        // PUT /api/livros/{id}
        [AllowAnonymous]
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult Atualizar(int id, Livro livro)
        {
            // Tenta atualizar o livro
            bool atualizado = _livroRepository.Atualizar(id, livro);

            // Se o livro não existir, retorna 404
            if (!atualizado)
            {
                return NotFound();
            }

            // Atualização realizada com sucesso
            return StatusCode(204);
        }

        // DELETE /api/livros/{id}
        [Authorize]
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult Deletar(int id)
        {
            try
            {
                // Tenta excluir o livro
                bool deletado = _livroRepository.Deletar(id);

                // Se o livro não existir, retorna 404
                if (!deletado)
                {
                    return NotFound();
                }

                // Exclusão realizada com sucesso
                return StatusCode(204);
            }
            catch (Exception)
            {
                // Erro inesperado durante a exclusão
                return StatusCode(500);
            }
        }

    }
}