using MySql.Data.MySqlClient;
using PrototypePotech.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.ComponentModel.Design.ObjectSelectorEditor;

namespace PrototypePotech.Dados
{
    internal class ProdutoDAO
    {
        public int Inserir(Produto produto)
        {
            const string sql =
                "INSERT INTO produto (nome, codigo, " +
                "linha, cor, quantidade, tamanho, preco) " +
                "VALUES (@nome, @codigo, @linha, @cor, @quantidade, @tamanho, @preco)";

            using (var conexao = Conexao.ObterConexao())
            {
                using (var comando = new MySqlCommand(sql, conexao))
                {


                    comando.Parameters.AddWithValue("@nome", produto.Nome);
                    comando.Parameters.AddWithValue("@codigo", produto.Codigo);
                    comando.Parameters.AddWithValue("@linha", produto.Linha);
                    comando.Parameters.AddWithValue("@cor", produto.Cor);
                    comando.Parameters.AddWithValue("@quantidade", produto.Quantidade);
                    comando.Parameters.AddWithValue("@tamanho", produto.Tamanho);
                    comando.Parameters.AddWithValue("@preco", produto.Preco);

                    comando.ExecuteNonQuery();
                    produto.Id_Produto = (int)comando.LastInsertedId;
                    return produto.Id_Produto;
                }
            }
        }
        public List<Produto> ListarTodos()
        {
            const string sql = "SELECT * FROM produto ORDER BY id_produto ASC";
            var produtos = new List<Produto>();

            using (var conexao = Conexao.ObterConexao())
            {
                using (var comando = new MySqlCommand(sql, conexao))
                {
                    using (var leitor = comando.ExecuteReader())
                    {
                        while (leitor.Read())
                        {
                            produtos.Add(MapearProduto(leitor));
                        }
                    }
                }
            }
            return produtos;
        }
        public Produto BuscarPorId(int id_produto)
        {
            const string sql =
                "SELECT id_produto, nome, codigo, " +
                "linha, cor, quantidade, tamanho, preco " +
                "FROM produto WHERE id_produto = @id_produto";

            using (var conexao = Conexao.ObterConexao())
            {
                using (var comando = new MySqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@id_produto", id_produto);

                    using (var leitor = comando.ExecuteReader())
                    {
                        return leitor.Read() ? MapearProduto(leitor) : null;
                    }
                }
            }
        }
        public DataTable ListarParaPedido()
        {
            const string sql = "SELECT id_produto, nome, cor, tamanho, preco FROM produto ORDER BY nome";

            using (var conexao = Conexao.ObterConexao())
            using (var adapter = new MySqlDataAdapter(sql, conexao))
            {
                var tabela = new DataTable();
                adapter.Fill(tabela);
                return tabela;
            }
        }

        public List<Produto> BuscarPorNome(string trecho)
        {
            const string sql =
                "SELECT id_produto, nome, codigo, " +
                "linha, cor, quantidade, tamanho, preco FROM produto " +
                "WHERE nome LIKE @trecho ORDER BY nome";

            using (var conexao = Conexao.ObterConexao())
            {
                using (var comando = new MySqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@trecho", $"%{trecho}%");
                    return LerProdutos(comando);
                }
            }
        }
        public int ContarProdutos()
        {
            const string sql = "SELECT COUNT(*) FROM produto";

            using (var conexao = Conexao.ObterConexao())
            {
                using (var comando = new MySqlCommand(sql, conexao))
                {
                    return Convert.ToInt32(comando.ExecuteScalar());
                }
            }
        }
        public bool Atualizar(Produto produto)
        {
            const string sql =
                "UPDATE produto SET nome = @nome, codigo = @codigo, linha = @linha, " +
                "cor = @cor, quantidade = @quantidade," +
                "tamanho = @tamanho, preco = @preco WHERE id_produto = @id_produto";

            using (var conexao = Conexao.ObterConexao())
            {
                using (var comando = new MySqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@nome", produto.Nome);
                    comando.Parameters.AddWithValue("@codigo", produto.Codigo);
                    comando.Parameters.AddWithValue("@linha", produto.Linha);
                    comando.Parameters.AddWithValue("@cor", produto.Cor);
                    comando.Parameters.AddWithValue("@quantidade", produto.Quantidade);
                    comando.Parameters.AddWithValue("@tamanho", produto.Tamanho);
                    comando.Parameters.AddWithValue("@preco", produto.Preco);
                    comando.Parameters.AddWithValue("@id_produto", produto.Id_Produto);

                    int linhas = comando.ExecuteNonQuery();
                    return linhas > 0;
                }
            }
        }
        private static Produto MapearProduto(MySqlDataReader leitor)
        {
            return new Produto
            {
                Id_Produto = leitor.GetInt32("id_produto"),
                Nome = leitor.GetString("nome"),
                Codigo = leitor.GetString("codigo"),
                Linha = leitor.GetString("linha"),
                Cor = leitor.GetString("cor"),
                Quantidade = leitor.GetInt32("quantidade"),
                Tamanho = leitor.GetString("tamanho"),
                Preco = leitor.GetDecimal("preco")
            };
        }
        public bool Excluir(int id_produto)
        {
            const string sql = "DELETE FROM produto WHERE id_produto = @id_produto";

            using (var conexao = Conexao.ObterConexao())
            {
                using (var comando = new MySqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@id_produto", id_produto);
                    return comando.ExecuteNonQuery() > 0;
                }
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

        public int ContarItensDoProduto(int id_produto)
        {
            const string sql = "SELECT COUNT(*) FROM item_pedido WHERE id_produto = @id_produto";

            using (var conexao = Conexao.ObterConexao())
            {
                using (var comando = new MySqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@id_produto", id_produto);
                    return Convert.ToInt32(comando.ExecuteScalar());
                }
            }
        }
    }
}
