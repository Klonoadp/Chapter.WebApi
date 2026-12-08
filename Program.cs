using Chapter.WebApi.Contexts;
using Chapter.WebApi.Repositories;
using Chapter.WebApi.Swagger;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Adiciona os serviços necessários para a aplicação
builder.Services.AddControllers();

// Registra o contexto do banco de dados
builder.Services.AddScoped<ChapterContext, ChapterContext>();

// Registra o repositório de livros
builder.Services.AddTransient<LivroRepository, LivroRepository>();

// Registra o repositório de usuários
builder.Services.AddTransient<UsuarioRepository, UsuarioRepository>();

// Configura o Swagger
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ChapterApi",
        Version = "v1"
    });

    // Define o esquema de autenticação JWT
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Informe o token JWT para autenticação.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    // Configura a utilização do token nas requisições
    c.OperationFilter<SwaggerAuthorizeFilter>();
});

// Define a forma de autenticação
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme =
        JwtBearerDefaults.AuthenticationScheme;

    options.DefaultChallengeScheme =
        JwtBearerDefaults.AuthenticationScheme;
})

// Define os parâmetros de validação do token
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        // Valida quem está solicitando
        ValidateIssuer = true,

        // Valida quem está recebendo
        ValidateAudience = true,

        // Define se o tempo de expiração será validado
        ValidateLifetime = true,

        // Criptografia e validação da chave de autenticação
        IssuerSigningKey = new SymmetricSecurityKey(
            Convert.FromBase64String(
                builder.Configuration["Jwt:Key"]
                ?? throw new InvalidOperationException(
                    "A chave JWT não foi configurada."
                )
            )
        ),

        // Valida o tempo de expiração do token
        ClockSkew = TimeSpan.FromMinutes(30),

        // Nome do issuer, de onde está vindo
        ValidIssuer = "chapter.webapi",

        // Nome do audience, para onde está indo
        ValidAudience = "chapter.webapi",

        // Exige que o token tenha assinatura válida
        ValidateIssuerSigningKey = true
    };
});

// Habilita a autorização
builder.Services.AddAuthorization();

var app = builder.Build();

// Tratamento de exceções
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = 500;
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsJsonAsync(new
        {
            status = 500,
            mensagem = "Ocorreu um erro interno no servidor."
        });
    });
});

// Configura o ambiente de desenvolvimento
if (app.Environment.IsDevelopment())
{
    // Ativa o middleware para uso do Swagger
    app.UseSwagger();

    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint(
            "/swagger/v1/swagger.json",
            "ChapterApi v1"
        );
    });
}

// Configura o roteamento
app.UseRouting();

// Habilita a autenticação
app.UseAuthentication();

// Habilita a autorização
app.UseAuthorization();

// Mapeia os Controllers
app.MapControllers();

app.Run();