using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypePotech.Modelo
{
    internal class Item_Pedido
    {
            public int Id_ItemPedido { get; set; }
            public int IdPedido { get; set; }
            public int IdProduto { get; set; }
            public int Quantidade { get; set; }
            public decimal PrecoUnitario { get; set; }
        

    }
}
