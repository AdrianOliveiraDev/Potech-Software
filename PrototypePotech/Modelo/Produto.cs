using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypePotech.Modelo
{
    internal class Produto
    {
        public int Id_Produto { get; set; }
        public string Nome {  get; set; }
        public string Codigo {  get; set; }
        public string Linha { get; set; }
        public string Cor {  get; set; }
        public int Quantidade { get; set; }
        public string Tamanho { get; set; }
        public decimal Preco {  get; set; }

        public override string ToString()
        {
            return $"{this.Id_Produto} | {this.Nome} | {this.Codigo} | {this.Linha} |" +
                $"{this.Cor} | {this.Quantidade} | {this.Tamanho} | {this.Preco}";
        }

    }
}
