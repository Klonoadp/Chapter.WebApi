CREATE DATABASE Chapter
CHARACTER SET utf8mb4
COLLATE utf8mb4_unicode_ci;

USE Chapter;

CREATE TABLE Livros (
    Id INT NOT NULL AUTO_INCREMENT,
    Titulo VARCHAR(150) NOT NULL,
    QuantidadePaginas INT NOT NULL,
    Disponivel BOOLEAN NOT NULL,

    CONSTRAINT PK_Livros PRIMARY KEY (Id)
);

CREATE TABLE Usuarios (
    Id INT NOT NULL AUTO_INCREMENT,
    Email VARCHAR(255) NOT NULL,
    Senha VARCHAR(255) NOT NULL,

    CONSTRAINT PK_Usuarios PRIMARY KEY (Id)
);

INSERT INTO Livros (
    Titulo,
    QuantidadePaginas,
    Disponivel
)
VALUES
    ('Título A', 120, TRUE),
    ('Título B', 220, FALSE);

INSERT INTO Usuarios (
    Email,
    Senha
)
VALUES (
    'email@email.com',
    '1234'
);

SELECT * FROM Livros;

SELECT * FROM Usuarios;