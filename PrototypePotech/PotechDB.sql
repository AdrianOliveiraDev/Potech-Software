CREATE DATABASE IF NOT EXISTS potechdb
CHARACTER SET utf8mb4
COLLATE utf8mb4_unicode_ci;

USE potechdb;

DROP TABLE IF EXISTS item_pedido;
DROP TABLE IF EXISTS produto;
DROP TABLE IF EXISTS pedido;
DROP TABLE IF EXISTS cliente;
DROP TABLE IF EXISTS vendedor;

CREATE TABLE vendedor (
    id_vendedor INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(100) NOT NULL,
    cpf VARCHAR(14) NOT NULL UNIQUE,
    telefone VARCHAR(20) NOT NULL,
    email VARCHAR(100)
);

CREATE TABLE cliente (
    id_cliente INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(100) NOT NULL,
    cpf VARCHAR(14) NOT NULL UNIQUE,
    data_nascimento DATE,
    telefone VARCHAR(20) NOT NULL,
    cep VARCHAR(10) NOT NULL,
    rua VARCHAR(100) NOT NULL,
    numero VARCHAR(20) NOT NULL,
    complemento VARCHAR(40),
    bairro VARCHAR(40) NOT NULL,
    cidade VARCHAR(40) NOT NULL,
    estado CHAR(2) NOT NULL
);

CREATE TABLE produto (
    id_produto INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(100) NOT NULL,
    codigo VARCHAR(40) NOT NULL UNIQUE,
    linha VARCHAR(40) NOT NULL,
    cor VARCHAR(20) NOT NULL,
    quantidade INT NOT NULL DEFAULT 0,
    tamanho VARCHAR(40) NOT NULL,
    preco DECIMAL(10,2) NOT NULL
);

CREATE TABLE pedido (
    id_pedido INT AUTO_INCREMENT PRIMARY KEY,
    id_cliente INT NOT NULL,
    id_vendedor INT NOT NULL,
    data_pedido DATETIME NOT NULL,
    status_pedido VARCHAR(30) NOT NULL,
    valor_total DECIMAL(10,2) NOT NULL,
    forma_pagamento VARCHAR(20) NOT NULL,
    CONSTRAINT fk_pedido_cliente FOREIGN KEY (id_cliente) REFERENCES cliente(id_cliente),
    CONSTRAINT fk_pedido_vendedor FOREIGN KEY (id_vendedor) REFERENCES vendedor(id_vendedor)
);

CREATE TABLE item_pedido (
    id_item_pedido INT AUTO_INCREMENT PRIMARY KEY,
    id_pedido INT NOT NULL,
    id_produto INT NOT NULL,
    quantidade INT NOT NULL,
    preco_unitario DECIMAL(10,2) NOT NULL,
    CONSTRAINT fk_item_pedido FOREIGN KEY (id_pedido) REFERENCES pedido(id_pedido),
    CONSTRAINT fk_item_produto FOREIGN KEY (id_produto) REFERENCES produto(id_produto)
);


INSERT INTO vendedor (nome, cpf, telefone, email) VALUES
('Carlos Eduardo Lima', '111.222.333-44', '27991110001', 'carlos.lima@potech.com'),
('Ana Paula Souza', '222.333.444-55', '27991110002', 'ana.souza@potech.com'),
('Rafael Mendes', '333.444.555-66', '27991110003', 'rafael.mendes@potech.com'),
('Juliana Ferreira', '444.555.666-77', '27991110004', 'juliana.ferreira@potech.com'),
('Bruno Alves', '555.666.777-88', '27991110005', 'bruno.alves@potech.com'),
('Fernanda Costa', '666.777.888-99', '27991110006', 'fernanda.costa@potech.com');

INSERT INTO cliente (nome, cpf, data_nascimento, telefone, cep, rua, numero, complemento, bairro, cidade, estado) VALUES
('Maria Silva', '123.456.789-00', '1990-05-10', '27999990001', '29150-000', 'Rua das Flores', '120', 'Casa', 'Itacibá', 'Cariacica', 'ES'),
('João Pereira', '234.567.890-11', '1985-11-22', '27999990002', '29140-100', 'Avenida Central', '450', 'Apto 302', 'Campo Grande', 'Cariacica', 'ES'),
('Patrícia Oliveira', '345.678.901-22', '1998-03-15', '27999990003', '29100-200', 'Rua Coronel Monteiro', '88', NULL, 'Centro', 'Vitória', 'ES'),
('Lucas Santos', '456.789.012-33', '1993-07-30', '27999990004', '29060-300', 'Rua Sete de Setembro', '301', 'Fundos', 'Jardim da Penha', 'Vitória', 'ES'),
('Camila Rocha', '567.890.123-44', '2000-01-08', '27999990005', '29160-400', 'Rua Projetada A', '15', 'Bloco B', 'Porto de Santana', 'Cariacica', 'ES'),
('Thiago Nascimento', '678.901.234-55', '1987-09-17', '27999990006', '29020-500', 'Avenida Jerônimo Monteiro', '1000', NULL, 'Praia do Canto', 'Vitória', 'ES');

INSERT INTO produto (nome, codigo, linha, cor, quantidade, tamanho, preco) VALUES
('Garrafa Térmica', '0009871', 'Refrigerador', 'Azul', 50, '500ml', 109.90),
('Garrafa Eco Tupper', '00014745', 'Refrigerador', 'Preta', 30, '500ml', 89.90),
('Travessa Retangular', '0228166', 'Armazenagem', 'Cinza', 20, '650ml', 157.90),
('Travessa Retangular', '0002114', 'Armazenagem', 'Branco', 15, '400ml', 99.00),
('Garrafa Térmica', '00008744', 'Refrigerador', 'Rosa', 25, '300ml', 89.99),
('Copo Térmico', '00125989', 'Servir', 'Preto', 60, '1L', 112.99);

INSERT INTO pedido (id_cliente, id_vendedor, data_pedido, status_pedido, valor_total, forma_pagamento) VALUES
(1, 1, '2026-10-01 10:15:00', 'Finalizado', 219.80, 'Cartão de crédito'),
(2, 2, '2026-10-03 14:30:00', 'Finalizado', 89.90, 'Pix'),
(3, 3, '2026-10-07 09:45:00', 'Pendente', 157.90, 'Crediário'),
(4, 4, '2026-10-10 16:20:00', 'Finalizado', 99.00, 'Cartão de débito'),
(5, 5, '2026-10-14 11:05:00', 'Pendente', 89.99, 'Dinheiro'),
(6, 6, '2026-10-18 18:40:00', 'Finalizado', 225.98, 'Pix');

INSERT INTO item_pedido (id_pedido, id_produto, quantidade, preco_unitario) VALUES
(1, 1, 2, 109.90),
(2, 2, 1, 89.90),
(3, 3, 1, 157.90),
(4, 4, 1, 99.00),
(5, 5, 1, 89.99),
(6, 6, 2, 112.99);



SELECT * FROM vendedor;
SELECT * FROM produto;
SELECT * FROM cliente;
SELECT * FROM pedido;
SELECT * FROM item_pedido;