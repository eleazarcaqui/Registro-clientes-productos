using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegistroClientesProductos
{
    public class G10_Productos
    {
        public string G10_Codigo { get; set; }
        public string G10_Nombre { get; set; }
        public string G10_Categoria { get; set; }
        public decimal G10_Precio { get; set; }
        public int G10_Cantidad { get; set; }

        public G10_Productos(string codigo, string nombre, string categoria, decimal precio, int cantidad)
        {
            G10_Codigo = codigo;
            G10_Nombre = nombre;
            G10_Categoria = categoria;
            G10_Precio = precio;
            G10_Cantidad = cantidad;
        }
    }
}
