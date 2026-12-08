using Chapter.WebApi.Models;
using Chapter.WebApi.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Chapter.WebApi.Controllers
{
    /// <summary>
    /// Controller responsável pelos endpoints referentes ao Login
    /// </summary>

    // Define que o tipo de resposta da API será no formato JSON
    [Produces("application/json")]

    // Define que a rota de uma requisição será no formato
    // dominio/api/NomeController
    // http://localhost:5000/api/login
    [Route("api/[controller]")]

    // Define que é um controlador de API
    [ApiController]

    public class LoginController : ControllerBase
    {
        private readonly UsuarioRepository _usuarioRepository;
        private readonly IConfiguration _configuration;

        public LoginController(
            UsuarioRepository usuarioRepository,
            IConfiguration configuration)
        {
            _usuarioRepository = usuarioRepository;
            _configuration = configuration;
        }

        /// <summary>
        /// Valida o usuário
        /// </summary>
        /// <param name="login">
        /// Objeto login que contém o e-mail e a senha do usuário
        /// </param>
        /// <returns>
        /// Retorna um token com as informações do usuário
        /// </returns>

        // POST /api/login
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult Post(Usuario login)
        {
            // Busca o usuário pelo e-mail e senha
            Usuario? usuarioBuscado =
                _usuarioRepository.Login(login.Email, login.Senha);

            // Caso não encontre nenhum usuário
            if (usuarioBuscado == null)
            {
                return Unauthorized("E-mail ou senha inválidos!");
            }

            // Define os dados fornecidos no token (Payload)
            var claims = new[]
            {
                // Armazena o e-mail do usuário autenticado
                new Claim(
                    JwtRegisteredClaimNames.Email,
                    usuarioBuscado.Email
                ),

                // Armazena o ID do usuário autenticado
                new Claim(
                    JwtRegisteredClaimNames.Jti,
                    usuarioBuscado.Id.ToString()
                )
            };

            // Recupera a chave configurada no User Secrets
            var chaveBase64 = _configuration["Jwt:Key"]
                ?? throw new InvalidOperationException(
                    "A chave JWT não foi configurada."
                );

            // Utiliza os mesmos bytes da chave configurada
            // no Program.cs
            var key = new SymmetricSecurityKey(
                Convert.FromBase64String(chaveBase64)
            );

            // Define as credenciais do token
            var creds = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256
            );

            // Gera o token
            var token = new JwtSecurityToken(
                issuer: "chapter.webapi",
                audience: "chapter.webapi",
                claims: claims,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: creds
            );

            // Retorna Ok com o token
            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token)
            });
        }
    }
}