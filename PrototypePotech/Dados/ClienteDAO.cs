using MySql.Data.MySqlClient;
using PrototypePotech.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace PrototypePotech.Dados;

internal class ClienteDAO
{
    public int Inserir(Cliente cliente)
    {
        const string sql =
            "INSERT INTO cliente (nome, cpf, data_nascimento, telefone, rua, " +
            "numero, complemento, bairro, cep, cidade, estado) " +
            "VALUES (@nome, @cpf, @data_nascimento, @telefone, @rua, " +
            "@numero, @complemento, @bairro, @cep, @cidade, @estado)";

        using (var conexao = Conexao.ObterConexao())
        {
            using (var comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@nome", cliente.Nome);
                comando.Parameters.AddWithValue("@cpf", cliente.Cpf);
                comando.Parameters.AddWithValue("@data_nascimento", cliente.Data_Nascimento);
                comando.Parameters.AddWithValue("@telefone", cliente.Telefone);
                comando.Parameters.AddWithValue("@rua", cliente.Rua);
                comando.Parameters.AddWithValue("@numero", cliente.Numero);
                comando.Parameters.AddWithValue("@complemento", cliente.Complemento);
                comando.Parameters.AddWithValue("@bairro", cliente.Bairro);
                comando.Parameters.AddWithValue("@cep", cliente.Cep);
                comando.Parameters.AddWithValue("@cidade", cliente.Cidade);
                comando.Parameters.AddWithValue("@estado", cliente.Estado);

                comando.ExecuteNonQuery();
                cliente.Id_Cliente = (int)comando.LastInsertedId;
                return cliente.Id_Cliente;
            }
        }
    }

    public List<Cliente> ListarTodos()
    {
        const string sql = "SELECT * FROM cliente ORDER BY id_cliente ASC";
        var clientes = new List<Cliente>();

        using (var conexao = Conexao.ObterConexao())
        {
            using (var comando = new MySqlCommand(sql, conexao))
            {
                using (var leitor = comando.ExecuteReader())
                {
                    while (leitor.Read())
                    {
                        clientes.Add(MapearCliente(leitor));
                    }
                }
            }
        }
        return clientes;
    }

    public DataTable ListarParaPedido()
    {
        const string sql = "SELECT id_cliente, nome, cpf FROM cliente ORDER BY nome";

        using (var conexao = Conexao.ObterConexao())
        using (var adapter = new MySqlDataAdapter(sql, conexao))
        {
            var tabela = new DataTable();
            adapter.Fill(tabela);
            return tabela;
        }
    }

    public int ContarClientes()
    {
        const string sql = "SELECT COUNT(*) FROM cliente";

        using (var conexao = Conexao.ObterConexao())
        {
            using (var comando = new MySqlCommand(sql, conexao))
            {
                return Convert.ToInt32(comando.ExecuteScalar());
            }
        }
    }

    public int ContarPedidosDoCliente(int id_cliente)
    {
        const string sql = "SELECT COUNT(*) FROM pedido WHERE id_cliente = @id_cliente";

        using (var conexao = Conexao.ObterConexao())
        {
            using (var comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@id_cliente", id_cliente);
                return Convert.ToInt32(comando.ExecuteScalar());
            }
        }
    }

    public bool Atualizar(Cliente cliente)
    {
        const string sql =
            "UPDATE cliente SET nome = @nome, cpf = @cpf, " +
            "data_nascimento = @data_nascimento, telefone = @telefone, " +
            "rua = @rua, numero = @numero, complemento = @complemento, bairro = @bairro, " +
            "cep = @cep, cidade = @cidade, estado = @estado " +
            "WHERE id_cliente = @id_cliente";

        using (var conexao = Conexao.ObterConexao())
        {
            using (var comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@nome", cliente.Nome);
                comando.Parameters.AddWithValue("@cpf", cliente.Cpf);
                comando.Parameters.AddWithValue("@data_nascimento", cliente.Data_Nascimento);
                comando.Parameters.AddWithValue("@telefone", cliente.Telefone);
                comando.Parameters.AddWithValue("@rua", cliente.Rua);
                comando.Parameters.AddWithValue("@numero", cliente.Numero);
                comando.Parameters.AddWithValue("@complemento", cliente.Complemento);
                comando.Parameters.AddWithValue("@bairro", cliente.Bairro);
                comando.Parameters.AddWithValue("@cep", cliente.Cep);
                comando.Parameters.AddWithValue("@cidade", cliente.Cidade);
                comando.Parameters.AddWithValue("@estado", cliente.Estado);
                comando.Parameters.AddWithValue("@id_cliente", cliente.Id_Cliente);

                int linhas = comando.ExecuteNonQuery();
                return linhas > 0;
            }
        }
    }

    public bool Excluir(int id_cliente)
    {
        const string sql = "DELETE FROM cliente WHERE id_cliente = @id_cliente";

        using (var conexao = Conexao.ObterConexao())
        {
            using (var comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@id_cliente", id_cliente);
                return comando.ExecuteNonQuery() > 0;
            }
        }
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

}
