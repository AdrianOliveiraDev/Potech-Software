    using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace PrototypePotech.Dados
{
    internal class RelatorioDAO
    {
        public DataTable BuscarDados(string tabela)
        {
            string sql = "";

            switch (tabela)
            {
                case "Clientes":
                    sql = "SELECT * from cliente";
                    break;
                case "Pedidos":
                    sql = "SELECT * FROM pedido";
                    break;

                case "Produtos":
                    sql = "SELECT * FROM produto";
                    break;

                default:
                    throw new Exception("Tabela inválida: " + tabela);
            }
            DataTable dados = new DataTable();

            using (MySqlConnection conn = Conexao.ObterConexao())
            using (MySqlDataAdapter adapter = new MySqlDataAdapter(sql, conn))
            {
                adapter.Fill(dados);
            }

            return dados;
        }
    }
}
 
