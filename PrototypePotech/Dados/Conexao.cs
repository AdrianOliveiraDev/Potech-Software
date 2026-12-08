using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace PrototypePotech.Dados
{
    internal class Conexao
    {
        private const string StringConexao =
            "Server=localhost;Port=SUAPORTA;Database=potechdb;" +
            "Uid=SEUUSUARIO;Pwd=SUASENHA;";

        public static MySqlConnection ObterConexao()
        {
            var conexao = new MySqlConnection(StringConexao);
            conexao.Open();
            return conexao;
        }

        public static bool TestarConexao(out string mensagem)
        {
            try
            {
                using (var conexao = ObterConexao())
                {
                    mensagem = $"Conectado! MySQL {conexao.ServerVersion}";
                    return true;
                }
            }
            catch (MySqlException ex)
            {
                mensagem = $"Falha {ex.Number}: {ex.Message}";
                return false;
            }
        }
    }
}
