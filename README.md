# Sistema de Gerenciamento de Estoque e Vendas Tupperware (Potech)

Projeto acadêmico desenvolvido no CEET Vasco Coutinho, 2026.

## Sobre o sistema

Sistema desktop para Windows de gestão de uma loja de vendas Tupperware. Permite cadastrar clientes, pedidos e produtos, controlar o estoque e gerar relatórios em PDF.

Desenvolvido pela equipe Sistela (Adrian de Oliveira Prates, Christiane Gomes da Silva Alves, Kauã Ferreira de Almeida, Matheus Rohr Colombi e Rafaela Malagutti de Almeida).

## Tecnologias

- C# com .NET 8 (net8.0-windows)
- Windows Forms
- MySQL 8.0 (banco `potechdb`)
- Conector MySql.Data 26.10
- QuestPDF (geração de relatórios em PDF)

## Estrutura do projeto

- `Telas/`: formulários da interface
- `Servicos/`: regras de negócio
- `Dados/`: acesso ao banco de dados
- `Modelo/`: classes de domínio
- `Imagens Potech/`: imagens usadas na interface
- `PotechDB.sql`: script SQL de criação do banco

## Pré-requisitos

- Windows 10 ou 11
- Visual Studio 2022 com o workload ".NET desktop development"
- .NET 8 SDK
- MySQL Server 8.0 e MySQL Workbench 8.0 CE

## Como executar

1. Crie o banco executando o script `PotechDB` no MySQL Workbench.
2. Ajuste a string de conexão em [arquivo onde ela fica] com o seu servidor, usuário e senha do MySQL.
3. Abra `PrototypePotech.sln` no Visual Studio 2022.
4. Restaure os pacotes NuGet (MySql.Data e QuestPDF). Normalmente o Visual Studio faz isso sozinho ao abrir o projeto.
5. Pressione F5 para executar.

## Autores

- [Seu nome] - [matrícula, se o professor pedir]
