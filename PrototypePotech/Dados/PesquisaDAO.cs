using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using PrototypePotech.Modelo;

namespace PrototypePotech.Dados
{
    internal class PesquisaDAO
    {
        #region PRODUTOS

        public List<Produto> ListarProdutosTodos()
        {
            const string sql = "SELECT id_produto, nome, codigo, linha, cor, quantidade, tamanho, preco FROM produto ORDER BY nome";
            using (var conexao = Conexao.ObterConexao())
            using (var comando = new MySqlCommand(sql, conexao))
            {
                return LerProdutos(comando);
            }
        }

        public List<Produto> BuscarProdutoPorId(int id)
        {
            const string sql = "SELECT id_produto, nome, codigo, linha, cor, quantidade, tamanho, preco FROM produto WHERE id_produto = @id";
            using (var conexao = Conexao.ObterConexao())
            using (var comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@id", id);
                return LerProdutos(comando);
            }
        }

        public List<Produto> BuscarProdutosPorNome(string trecho)
        {
            const string sql = "SELECT id_produto, nome, codigo, linha, cor, quantidade, tamanho, preco FROM produto WHERE nome LIKE @trecho ORDER BY nome";
            using (var conexao = Conexao.ObterConexao())
            using (var comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@trecho", $"%{trecho}%");
                return LerProdutos(comando);
            }
        }

        public List<Produto> BuscarProdutosPorEstoque(int quantidade)
        {
            const string sql = "SELECT id_produto, nome, codigo, linha, cor, quantidade, tamanho, preco FROM produto WHERE quantidade = @quantidade ORDER BY nome";
            using (var conexao = Conexao.ObterConexao())
            using (var comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@quantidade", quantidade);
                return LerProdutos(comando);
            }
        }

        public List<Produto> ListarProdutosBaixoEstoque()
        {
            const string sql = "SELECT id_produto, nome, codigo, linha, cor, quantidade, tamanho, preco FROM produto WHERE quantidade <= 10 ORDER BY nome ASC";
            using (var conexao = Conexao.ObterConexao())
            using (var comando = new MySqlCommand(sql, conexao))
            {
                return LerProdutos(comando);
            }
        }

        private static List<Produto> LerProdutos(MySqlCommand comando)
        {
            var produtos = new List<Produto>();
            using (var leitor = comando.ExecuteReader())
            {
                while (leitor.Read())
                {
                    produtos.Add(MapearProduto(leitor));
                }
            }
            return produtos;
        }

        private static Produto MapearProduto(MySqlDataReader leitor)
        {
            return new Produto
            {
                Id_Produto = leitor.GetInt32("id_produto"),
                Nome = LerTexto(leitor, "nome"),
                Codigo = LerTexto(leitor, "codigo"),
                Linha = LerTexto(leitor, "linha"),
                Cor = LerTexto(leitor, "cor"),
                Quantidade = leitor.GetInt32("quantidade"),
                Tamanho = LerTexto(leitor, "tamanho"),
                Preco = leitor.GetDecimal("preco")
            };
        }

        #endregion

        #region PEDIDOS

        public List<Pedidos> ListarPedidosTodos()
        {
            const string sql = "SELECT id_pedido, id_cliente, id_vendedor, data_pedido, status_pedido, valor_total, forma_pagamento FROM pedido ORDER BY data_pedido";
            using (var conexao = Conexao.ObterConexao())
            using (var comando = new MySqlCommand(sql, conexao))
            {
                return LerPedidos(comando);
            }
        }

        public List<Pedidos> BuscarPedidoPorId(int id)
        {
            const string sql = "SELECT id_pedido, id_cliente, id_vendedor, data_pedido, status_pedido, valor_total, forma_pagamento FROM pedido WHERE id_pedido = @id";
            using (var conexao = Conexao.ObterConexao())
            using (var comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@id", id);
                return LerPedidos(comando);
            }
        }

        public List<Pedidos> BuscarPedidosPorCliente(int idCliente)
        {
            const string sql = "SELECT id_pedido, id_cliente, id_vendedor, data_pedido, status_pedido, valor_total, forma_pagamento FROM pedido WHERE id_cliente = @id ORDER BY data_pedido DESC";
            using (var conexao = Conexao.ObterConexao())
            using (var comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@id", idCliente);
                return LerPedidos(comando);
            }
        }

        private static List<Pedidos> LerPedidos(MySqlCommand comando)
        {
            var pedidos = new List<Pedidos>();
            using (var leitor = comando.ExecuteReader())
            {
                while (leitor.Read())
                {
                    pedidos.Add(MapearPedido(leitor));
                }
            }
            return pedidos;
        }

        private static Pedidos MapearPedido(MySqlDataReader leitor)
        {
            return new Pedidos
            {
                Id_pedido = leitor.GetInt32("id_pedido"),
                Id_cliente = leitor.GetInt32("id_cliente"),
                Id_vendedor = leitor.GetInt32("id_vendedor"),
                Data_pedido = leitor.GetDateTime("data_pedido"),
                Status = LerTexto(leitor, "status_pedido"),
                Valor_total = leitor.GetDecimal("valor_total"),
                Forma_pagamento = LerTexto(leitor, "forma_pagamento")
            };
        }

        #endregion

        #region CLIENTES

        public List<Cliente> ListarClientesTodos()
        {
            const string sql = "SELECT id_cliente, nome, cpf, data_nascimento, telefone, cep, rua, numero, complemento, bairro, " +
                "cidade, estado FROM cliente ORDER BY nome";
            using (var conexao = Conexao.ObterConexao())
            using (var comando = new MySqlCommand(sql, conexao))
            {
                return LerClientes(comando);
            }
        }

        public List<Cliente> BuscarClientesPorNome(string trecho)
        {
            const string sql = "SELECT id_cliente, nome, cpf, data_nascimento, telefone, cep, rua, numero, complemento, bairro, " +
                "cidade, estado FROM cliente WHERE nome LIKE @trecho ORDER BY nome";
            using (var conexao = Conexao.ObterConexao())
            using (var comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@trecho", $"%{trecho}%");
                return LerClientes(comando);
            }
        }

        public List<Cliente> BuscarClientesPorCpf(string trecho)
        {
            const string sql = "SELECT id_cliente, nome, cpf, data_nascimento, telefone, cep, rua, numero, complemento, bairro, " +
                "cidade, estado FROM cliente WHERE cpf LIKE @trecho ORDER BY nome";
            using (var conexao = Conexao.ObterConexao())
            using (var comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@trecho", $"%{trecho}%");
                return LerClientes(comando);
            }
        }

        public List<Cliente> BuscarClientePorId(int id)
        {
            const string sql = "SELECT id_cliente, nome, cpf, data_nascimento, telefone, cep, rua, numero, complemento, bairro, " +
                "cidade, estado FROM cliente WHERE id_cliente = @id";
            using (var conexao = Conexao.ObterConexao())
            using (var comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@id", id);
                return LerClientes(comando);
            }
        }

        private static List<Cliente> LerClientes(MySqlCommand comando)
        {
            var clientes = new List<Cliente>();
            using (var leitor = comando.ExecuteReader())
            {
                while (leitor.Read())
                {
                    clientes.Add(MapearCliente(leitor));
                }
            }
            return clientes;
        }

        private static Cliente MapearCliente(MySqlDataReader leitor)
        {
            return new Cliente
            {
                Id_Cliente = leitor.GetInt32("id_cliente"),
                Nome = LerTexto(leitor, "nome"),
                Cpf = LerTexto(leitor, "cpf"),
                Data_Nascimento = leitor.GetDateTime("data_nascimento"),
                Telefone = LerTexto(leitor, "telefone"),
                Cep = LerTexto(leitor, "cep"),
                Rua = LerTexto(leitor, "rua"),
                Numero = LerTexto(leitor, "numero"),
                Complemento = LerTexto(leitor, "complemento"),
                Bairro = LerTexto(leitor, "bairro"),
                Cidade = LerTexto(leitor, "cidade"),
                Estado = LerTexto(leitor, "estado")
            };
        }

        private static string LerTexto(MySqlDataReader leitor, string coluna)
        {
            int posicao = leitor.GetOrdinal(coluna);          
            return leitor.IsDBNull(posicao) ? "" : leitor.GetString(posicao);
        }

        #endregion
    }
}