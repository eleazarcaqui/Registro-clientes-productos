using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegistroClientesProductos
{
    public class G10_Archivo
    {
        private string G10_RutaClientes = "cliente.txt";
        private string G10_RutaProductos = "producto.txt";

        public void G10_GuardarClientes(List<G10_Clientes> clientes)
        {
            using (StreamWriter sw = new StreamWriter(G10_RutaClientes))
            {
                foreach (var c in clientes)
                {
                    sw.WriteLine($"{c.G10_Nombres};{c.G10_Apellidos};{c.G10_DNI};{c.G10_Celular};{c.G10_TotalGastado()}");
                }
            }
        }

        public List<G10_Clientes> G10_CargarClientes()
        {
            List<G10_Clientes> clientes = new List<G10_Clientes>();
            if (File.Exists(G10_RutaClientes))
            {
                string[] lineas = File.ReadAllLines(G10_RutaClientes);
                foreach (var linea in lineas)
                {
                    string[] datos = linea.Split(';');
                    if (datos.Length >= 4)
                    {
                        G10_Clientes c = new G10_Clientes(datos[0], datos[1], datos[2], datos[3]);
                        clientes.Add(c);
                    }
                }
            }
            return clientes;
        }

        public void G10_GuardarProductos(List<G10_Productos> productos)
        {
            using (StreamWriter sw = new StreamWriter(G10_RutaProductos))
            {
                foreach (var p in productos)
                {
                    sw.WriteLine($"{p.G10_Codigo};{p.G10_Nombre};{p.G10_Categoria};{p.G10_Precio};{p.G10_Cantidad}");
                }
            }
        }
        public List<G10_Productos> G10_CargarProductos()
        {
            List<G10_Productos> productos = new List<G10_Productos>();
            if (File.Exists(G10_RutaProductos))
            {
                string[] lineas = File.ReadAllLines(G10_RutaProductos);
                foreach (var linea in lineas)
                {
                    string[] datos = linea.Split(';');
                    if (datos.Length >= 5)
                    {
                        G10_Productos p = new G10_Productos(datos[0], datos[1], datos[2], decimal.Parse(datos[3]), int.Parse(datos[4]));
                        productos.Add(p);
                    }
                }
            }
            return productos;
        }
    }
}
