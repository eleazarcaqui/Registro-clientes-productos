using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RegistroClientesProductos
{
    public partial class Form1 : Form
    {
        private List<G10_Clientes> G10_listaClientes = new List<G10_Clientes>();
        private List<G10_Productos> G10_listaProductos = new List<G10_Productos>();
        private G10_Archivo G10_archivo = new G10_Archivo();

        public Form1()
        {
            InitializeComponent();
            G10_btnRegistrarCliente.Click += G10_btnRegistrarCliente_Click;
            G10_btnRegistrarProducto.Click += G10_btnRegistrarProducto_Click;
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            G10_listaClientes = G10_archivo.G10_CargarClientes();
            G10_listaProductos = G10_archivo.G10_CargarProductos();

            G10_ActualizarClientes();
            G10_ActualizarProductos();
        }

        private bool G10_ValidarDNI(string dni, int i = 0)
        {
            if (dni.Length != 8) return false;
            if (i == dni.Length) return true;
            if (!char.IsDigit(dni[i])) return false;
            return G10_ValidarDNI(dni, i + 1);
        }

        private bool G10_ValidarCelular(string celular, int i = 0)
        {
            if (celular.Length != 9) return false;
            if (i == celular.Length) return true;
            if (!char.IsDigit(celular[i])) return false;
            return G10_ValidarCelular(celular, i + 1);
        }

        private void G10_btnRegistrarCliente_Click(object sender, EventArgs e)
        {
            if (!G10_ValidarDNI(G10_txtDNI.Text))
            {
                MessageBox.Show("El DNI debe tener exactamente 8 dígitos numéricos.");
                return;
            }

            if (!G10_ValidarCelular(G10_txtCelular.Text))
            {
                MessageBox.Show("El celular debe tener exactamente 9 dígitos numéricos.");
                return;
            }

            var cliente = new G10_Clientes(
                G10_txtNombres.Text,
                G10_txtApellidos.Text,
                G10_txtDNI.Text,
                G10_txtCelular.Text
            );

            G10_listaClientes.Add(cliente);
            G10_ActualizarClientes();
            MessageBox.Show("Cliente registrado con éxito");

            G10_txtNombres.Clear();
            G10_txtApellidos.Clear();
            G10_txtDNI.Clear();
            G10_txtCelular.Clear();
        }


        private void G10_btnRegistrarProducto_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(G10_txtCodigo.Text) ||
                string.IsNullOrWhiteSpace(G10_txtNombreProducto.Text) ||
                string.IsNullOrWhiteSpace(G10_txtCategoria.Text) ||
                string.IsNullOrWhiteSpace(G10_txtPrecio.Text))
            {
                MessageBox.Show("Debe llenar todos los campos del producto.");
                return;
            }

            try
            {
                decimal precio = decimal.Parse(G10_txtPrecio.Text);

                G10_Productos producto = new G10_Productos(
                    G10_txtCodigo.Text,
                    G10_txtNombreProducto.Text,
                    G10_txtCategoria.Text,
                    precio,
                    1 
                );

                G10_listaProductos.Add(producto);
                G10_ActualizarProductos();
                G10_txtCodigo.Clear();
                G10_txtNombreProducto.Clear();
                G10_txtCategoria.Clear();
                G10_txtPrecio.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar producto: " + ex.Message);
            }
        }

        private void G10_btnAsignarProducto_Click(object sender, EventArgs e)
        {
            if (G10_cboClientes.SelectedIndex == -1 || G10_cboProductos.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un cliente y un producto.");
                return;
            }

            var cliente = G10_listaClientes[G10_cboClientes.SelectedIndex];
            var producto = G10_listaProductos[G10_cboProductos.SelectedIndex];

            cliente.G10_ProductosComprados.Add(producto);

            G10_lblTotalGastado.Text = $"Total Gastado: S/ {cliente.G10_TotalGastado():0.00}";

            MessageBox.Show($"Producto asignado a {cliente.G10_Nombres} {cliente.G10_Apellidos}");
        }

        private void G10_btnGuardarClientes_Click(object sender, EventArgs e)
        {
            G10_archivo.G10_GuardarClientes(G10_listaClientes);
            MessageBox.Show("Clientes guardados correctamente en cliente.txt");
        }

        private void G10_btnGuardarProductos_Click(object sender, EventArgs e)
        {
            G10_archivo.G10_GuardarProductos(G10_listaProductos);
            MessageBox.Show("Productos guardados correctamente en producto.txt");
        }

        private void G10_btnCargarDatos_Click(object sender, EventArgs e)
        {
            G10_listaClientes = G10_archivo.G10_CargarClientes();
            G10_listaProductos = G10_archivo.G10_CargarProductos();

            G10_ActualizarClientes();
            G10_ActualizarProductos();
        }

        private void G10_ActualizarClientes()
        {
            G10_dgvClientes.DataSource = null;
            G10_dgvClientes.DataSource = G10_listaClientes;

            G10_cboClientes.Items.Clear();
            foreach (var c in G10_listaClientes)
            {
                G10_cboClientes.Items.Add($"{c.G10_Nombres} {c.G10_Apellidos}");
            }
        }

        private void G10_ActualizarProductos()
        {
            // ListBox de productos
            G10_lstProductos.Items.Clear();
            foreach (var p in G10_listaProductos)
            {
                G10_lstProductos.Items.Add($"{p.G10_Codigo} - {p.G10_Nombre} ({p.G10_Categoria}) S/ {p.G10_Precio}");
            }

            // ComboBox de productos
            G10_cboProductos.Items.Clear();
            foreach (var p in G10_listaProductos)
            {
                G10_cboProductos.Items.Add($"{p.G10_Nombre} - S/ {p.G10_Precio}");
            }
        }

    }
}
