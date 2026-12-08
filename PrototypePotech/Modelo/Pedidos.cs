using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypePotech.Modelo
{
    internal class Pedidos
    {
        public int Id_pedido { get; set; }
        public int Id_cliente { get; set; }
        public int Id_vendedor { get; set; }
        public DateTime Data_pedido { get; set; }
        public decimal Valor_total { get; set; }
        public string Status { get; set; }
        public string Forma_pagamento { get; set; }

        public Pedidos()
        {

            Data_pedido = DateTime.Now;
            Id_pedido = 0;
            Id_cliente = 0;
            Id_vendedor = 0;
            Valor_total = 0;
            Status = "";
            Forma_pagamento = "";
        }

        public override string ToString()
        {
            return Id_pedido + " " + Id_cliente + " " + Id_vendedor + " " + Data_pedido + " " + Valor_total + " " + Forma_pagamento +
             " " + Status;
        }
    }
}

