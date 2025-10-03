using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegistroClientesProductos
{

    public class G10_Clientes
    {
        public string G10_Nombres { get; set; }
        public string G10_Apellidos { get; set; }
        public string G10_DNI { get; set; }
        public string G10_Celular { get; set; }
        public List<G10_Productos> G10_ProductosComprados { get; set; } = new List<G10_Productos>();

        public G10_Clientes(string nombres, string apellidos, string dni, string celular)
        {
            G10_Nombres = nombres;
            G10_Apellidos = apellidos;
            G10_DNI = dni;
            G10_Celular = celular;
        }

        public decimal G10_TotalGastado()
        {
            return G10_ProductosComprados.Sum(prod => prod.G10_Precio * prod.G10_Cantidad);
        }
    }


}
