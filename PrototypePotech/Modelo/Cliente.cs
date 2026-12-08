using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypePotech.Modelo
{
    internal class Cliente
    {
        public int Id_Cliente { get; set; }
        public string Nome { get; set; }
        public string Cpf { get; set; }
        public DateTime Data_Nascimento { get; set; }
        public string Telefone { get; set; }
        public string Rua { get; set; }
        public string Complemento { get; set; }
        public string Bairro { get; set; }
        public string Cep { get; set; }
        public string Cidade { get; set; }
        public string Estado { get; set; }
        public string Numero { get; set; }

        public override string ToString()
        {
            return $"{this.Id_Cliente} | {this.Nome} | {this.Cpf} | {this.Data_Nascimento} |" +
                $"{this.Telefone} | {this.Rua} | {this.Numero}| {this.Complemento} | {this.Bairro} |" +
                $"{this.Cep} | {this.Cidade} | {this.Estado}";
        }
    }



}
