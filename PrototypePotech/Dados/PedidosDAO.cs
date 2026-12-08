using MySql.Data.MySqlClient;
using PrototypePotech.Modelo;
using System;
using System.Collections.Generic;

namespace PrototypePotech.Dados
{
    
    internal class PedidosDAO
    {

        public int SalvarPedido(int idCliente, int idVendedor, string formaPagamento, List<Item_Pedido> itens)
        {
            if (itens == null || itens.Count == 0)
                throw new ArgumentException("O pedido precisa ter pelo menos um item.");

            decimal total = 0;
            foreach (var i in itens) total += i.Quantidade * i.PrecoUnitario;

            using (var conexao = Conexao.ObterConexao())
            using (var transacao = conexao.BeginTransaction())
            {
                try
                {
                    
                    const string sqlEstoque =
                        "UPDATE produto SET quantidade = quantidade - @quantidade " +
                        "WHERE id_produto = @id_produto AND quantidade >= @quantidade";

                    foreach (var item in itens)
                    {
                        using (var cmd = new MySqlCommand(sqlEstoque, conexao, transacao))
                        {
                            cmd.Parameters.AddWithValue("@quantidade", item.Quantidade);
                            cmd.Parameters.AddWithValue("@id_produto", item.IdProduto);

                            if (cmd.ExecuteNonQuery() == 0)
                            {
                                throw new Exception(
                                    "Quantidade insuficiente em estoque para o produto " +
                                    item.IdProduto + ". Verifique o estoque e tente novamente.");
                            }
                        }
                    }

                    
                    const string sqlPedido =
                        "INSERT INTO pedido (id_cliente, id_vendedor, data_pedido, status_pedido, valor_total, forma_pagamento) " +
                        "VALUES (@id_cliente, @id_vendedor, @data_pedido, @status, @valor_total, @forma_pagamento)";

                    long idPedido;
                    using (var cmd = new MySqlCommand(sqlPedido, conexao, transacao))
                    {
                        cmd.Parameters.AddWithValue("@id_cliente", idCliente);
                        cmd.Parameters.AddWithValue("@id_vendedor", idVendedor);
                        cmd.Parameters.AddWithValue("@data_pedido", DateTime.Now);
                        cmd.Parameters.AddWithValue("@status", "Finalizado");
                        cmd.Parameters.AddWithValue("@valor_total", total);
                        cmd.Parameters.AddWithValue("@forma_pagamento", formaPagamento);
                        cmd.ExecuteNonQuery();
                        idPedido = cmd.LastInsertedId;
                    }

                    
                    const string sqlItem =
                        "INSERT INTO item_pedido (id_pedido, id_produto, quantidade, preco_unitario) " +
                        "VALUES (@id_pedido, @id_produto, @quantidade, @preco)";

                    foreach (var item in itens)
                    {
                        using (var cmd = new MySqlCommand(sqlItem, conexao, transacao))
                        {
                            cmd.Parameters.AddWithValue("@id_pedido", idPedido);
                            cmd.Parameters.AddWithValue("@id_produto", item.IdProduto);
                            cmd.Parameters.AddWithValue("@quantidade", item.Quantidade);
                            cmd.Parameters.AddWithValue("@preco", item.PrecoUnitario);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    transacao.Commit();
                    return (int)idPedido;
                }
                catch
                {
                    transacao.Rollback();
                    throw;
                }
            }
        }

        public int ContarPedidos()
        {
            const string sql = "SELECT COUNT(*) FROM pedido";

            using (var conexao = Conexao.ObterConexao())
            using (var comando = new MySqlCommand(sql, conexao))
            {
                return Convert.ToInt32(comando.ExecuteScalar());
            }
        }
    }
}