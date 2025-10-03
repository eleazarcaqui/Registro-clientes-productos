namespace RegistroClientesProductos
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.G10_btnRegistrarCliente = new System.Windows.Forms.Button();
            this.G10_btnRegistrarProducto = new System.Windows.Forms.Button();
            this.G10_txtNombres = new System.Windows.Forms.TextBox();
            this.G10_txtApellidos = new System.Windows.Forms.TextBox();
            this.G10_txtDNI = new System.Windows.Forms.TextBox();
            this.G10_txtCelular = new System.Windows.Forms.TextBox();
            this.G10_txtPrecio = new System.Windows.Forms.TextBox();
            this.G10_txtCategoria = new System.Windows.Forms.TextBox();
            this.G10_txtNombreProducto = new System.Windows.Forms.TextBox();
            this.G10_txtCodigo = new System.Windows.Forms.TextBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.G10_dgvClientes = new System.Windows.Forms.DataGridView();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.G10_lblTotalGastado = new System.Windows.Forms.Label();
            this.G10_cboClientes = new System.Windows.Forms.ComboBox();
            this.G10_cboProductos = new System.Windows.Forms.ComboBox();
            this.G10_btnAsignarProducto = new System.Windows.Forms.Button();
            this.G10_btnGuardarClientes = new System.Windows.Forms.Button();
            this.G10_btnGuardarProductos = new System.Windows.Forms.Button();
            this.G10_btnCargarDatos = new System.Windows.Forms.Button();
            this.G10_lstProductos = new System.Windows.Forms.ListBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.G10_dgvClientes)).BeginInit();
            this.groupBox5.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.G10_txtCelular);
            this.groupBox1.Controls.Add(this.G10_txtDNI);
            this.groupBox1.Controls.Add(this.G10_txtApellidos);
            this.groupBox1.Controls.Add(this.G10_txtNombres);
            this.groupBox1.Controls.Add(this.G10_btnRegistrarCliente);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(32, 32);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(302, 292);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Registro de Clientes";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.G10_txtPrecio);
            this.groupBox2.Controls.Add(this.G10_btnRegistrarProducto);
            this.groupBox2.Controls.Add(this.G10_txtCategoria);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.G10_txtNombreProducto);
            this.groupBox2.Controls.Add(this.G10_txtCodigo);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Location = new System.Drawing.Point(384, 32);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(338, 292);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Registro de Productos";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(17, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nombres:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(17, 83);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Apellidos:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(17, 133);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(33, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "DNI:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(17, 192);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(52, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "Celular:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(43, 194);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(49, 16);
            this.label5.TabIndex = 7;
            this.label5.Text = "Precio:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(43, 135);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(69, 16);
            this.label6.TabIndex = 6;
            this.label6.Text = "Categoria:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(43, 85);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(59, 16);
            this.label7.TabIndex = 5;
            this.label7.Text = "Nombre:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(43, 42);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(54, 16);
            this.label8.TabIndex = 4;
            this.label8.Text = "Código:";
            // 
            // G10_btnRegistrarCliente
            // 
            this.G10_btnRegistrarCliente.Location = new System.Drawing.Point(86, 237);
            this.G10_btnRegistrarCliente.Name = "G10_btnRegistrarCliente";
            this.G10_btnRegistrarCliente.Size = new System.Drawing.Size(134, 23);
            this.G10_btnRegistrarCliente.TabIndex = 4;
            this.G10_btnRegistrarCliente.Text = "Registrar cliente";
            this.G10_btnRegistrarCliente.UseVisualStyleBackColor = true;
            // 
            // G10_btnRegistrarProducto
            // 
            this.G10_btnRegistrarProducto.Location = new System.Drawing.Point(132, 237);
            this.G10_btnRegistrarProducto.Name = "G10_btnRegistrarProducto";
            this.G10_btnRegistrarProducto.Size = new System.Drawing.Size(142, 23);
            this.G10_btnRegistrarProducto.TabIndex = 5;
            this.G10_btnRegistrarProducto.Text = "Registrar Producto";
            this.G10_btnRegistrarProducto.UseVisualStyleBackColor = true;
            // 
            // G10_txtNombres
            // 
            this.G10_txtNombres.Location = new System.Drawing.Point(103, 34);
            this.G10_txtNombres.Name = "G10_txtNombres";
            this.G10_txtNombres.Size = new System.Drawing.Size(157, 22);
            this.G10_txtNombres.TabIndex = 5;
            // 
            // G10_txtApellidos
            // 
            this.G10_txtApellidos.Location = new System.Drawing.Point(103, 77);
            this.G10_txtApellidos.Name = "G10_txtApellidos";
            this.G10_txtApellidos.Size = new System.Drawing.Size(157, 22);
            this.G10_txtApellidos.TabIndex = 6;
            // 
            // G10_txtDNI
            // 
            this.G10_txtDNI.Location = new System.Drawing.Point(103, 130);
            this.G10_txtDNI.Name = "G10_txtDNI";
            this.G10_txtDNI.Size = new System.Drawing.Size(157, 22);
            this.G10_txtDNI.TabIndex = 7;
            // 
            // G10_txtCelular
            // 
            this.G10_txtCelular.Location = new System.Drawing.Point(103, 186);
            this.G10_txtCelular.Name = "G10_txtCelular";
            this.G10_txtCelular.Size = new System.Drawing.Size(157, 22);
            this.G10_txtCelular.TabIndex = 8;
            // 
            // G10_txtPrecio
            // 
            this.G10_txtPrecio.Location = new System.Drawing.Point(132, 186);
            this.G10_txtPrecio.Name = "G10_txtPrecio";
            this.G10_txtPrecio.Size = new System.Drawing.Size(157, 22);
            this.G10_txtPrecio.TabIndex = 12;
            // 
            // G10_txtCategoria
            // 
            this.G10_txtCategoria.Location = new System.Drawing.Point(132, 130);
            this.G10_txtCategoria.Name = "G10_txtCategoria";
            this.G10_txtCategoria.Size = new System.Drawing.Size(157, 22);
            this.G10_txtCategoria.TabIndex = 11;
            // 
            // G10_txtNombreProducto
            // 
            this.G10_txtNombreProducto.Location = new System.Drawing.Point(132, 77);
            this.G10_txtNombreProducto.Name = "G10_txtNombreProducto";
            this.G10_txtNombreProducto.Size = new System.Drawing.Size(157, 22);
            this.G10_txtNombreProducto.TabIndex = 10;
            // 
            // G10_txtCodigo
            // 
            this.G10_txtCodigo.Location = new System.Drawing.Point(132, 34);
            this.G10_txtCodigo.Name = "G10_txtCodigo";
            this.G10_txtCodigo.Size = new System.Drawing.Size(157, 22);
            this.G10_txtCodigo.TabIndex = 9;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.G10_dgvClientes);
            this.groupBox3.Location = new System.Drawing.Point(32, 350);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(449, 230);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Lista de clientes";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.G10_lstProductos);
            this.groupBox4.Location = new System.Drawing.Point(516, 360);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(363, 230);
            this.groupBox4.TabIndex = 3;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Listado de productos por Stock";
            // 
            // G10_dgvClientes
            // 
            this.G10_dgvClientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.G10_dgvClientes.Location = new System.Drawing.Point(7, 37);
            this.G10_dgvClientes.Name = "G10_dgvClientes";
            this.G10_dgvClientes.RowHeadersWidth = 51;
            this.G10_dgvClientes.RowTemplate.Height = 24;
            this.G10_dgvClientes.Size = new System.Drawing.Size(436, 187);
            this.G10_dgvClientes.TabIndex = 0;
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.G10_btnAsignarProducto);
            this.groupBox5.Controls.Add(this.G10_cboProductos);
            this.groupBox5.Controls.Add(this.G10_cboClientes);
            this.groupBox5.Controls.Add(this.G10_lblTotalGastado);
            this.groupBox5.Controls.Add(this.label10);
            this.groupBox5.Controls.Add(this.label9);
            this.groupBox5.Location = new System.Drawing.Point(789, 34);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(341, 290);
            this.groupBox5.TabIndex = 4;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Asignar Productos";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(7, 43);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(48, 16);
            this.label9.TabIndex = 0;
            this.label9.Text = "Cliente";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(7, 96);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(61, 16);
            this.label10.TabIndex = 1;
            this.label10.Text = "Producto";
            // 
            // G10_lblTotalGastado
            // 
            this.G10_lblTotalGastado.AutoSize = true;
            this.G10_lblTotalGastado.Location = new System.Drawing.Point(255, 242);
            this.G10_lblTotalGastado.Name = "G10_lblTotalGastado";
            this.G10_lblTotalGastado.Size = new System.Drawing.Size(51, 16);
            this.G10_lblTotalGastado.TabIndex = 2;
            this.G10_lblTotalGastado.Text = "label11";
            // 
            // G10_cboClientes
            // 
            this.G10_cboClientes.FormattingEnabled = true;
            this.G10_cboClientes.Location = new System.Drawing.Point(81, 35);
            this.G10_cboClientes.Name = "G10_cboClientes";
            this.G10_cboClientes.Size = new System.Drawing.Size(181, 24);
            this.G10_cboClientes.TabIndex = 3;
            // 
            // G10_cboProductos
            // 
            this.G10_cboProductos.FormattingEnabled = true;
            this.G10_cboProductos.Location = new System.Drawing.Point(81, 91);
            this.G10_cboProductos.Name = "G10_cboProductos";
            this.G10_cboProductos.Size = new System.Drawing.Size(181, 24);
            this.G10_cboProductos.TabIndex = 4;
            // 
            // G10_btnAsignarProducto
            // 
            this.G10_btnAsignarProducto.Location = new System.Drawing.Point(21, 160);
            this.G10_btnAsignarProducto.Name = "G10_btnAsignarProducto";
            this.G10_btnAsignarProducto.Size = new System.Drawing.Size(148, 23);
            this.G10_btnAsignarProducto.TabIndex = 5;
            this.G10_btnAsignarProducto.Text = "Asignar Productos";
            this.G10_btnAsignarProducto.UseVisualStyleBackColor = true;
            // 
            // G10_btnGuardarClientes
            // 
            this.G10_btnGuardarClientes.Location = new System.Drawing.Point(972, 381);
            this.G10_btnGuardarClientes.Name = "G10_btnGuardarClientes";
            this.G10_btnGuardarClientes.Size = new System.Drawing.Size(75, 23);
            this.G10_btnGuardarClientes.TabIndex = 5;
            this.G10_btnGuardarClientes.Text = "Clientes";
            this.G10_btnGuardarClientes.UseVisualStyleBackColor = true;
            // 
            // G10_btnGuardarProductos
            // 
            this.G10_btnGuardarProductos.Location = new System.Drawing.Point(972, 446);
            this.G10_btnGuardarProductos.Name = "G10_btnGuardarProductos";
            this.G10_btnGuardarProductos.Size = new System.Drawing.Size(84, 23);
            this.G10_btnGuardarProductos.TabIndex = 6;
            this.G10_btnGuardarProductos.Text = "Productos";
            this.G10_btnGuardarProductos.UseVisualStyleBackColor = true;
            // 
            // G10_btnCargarDatos
            // 
            this.G10_btnCargarDatos.Location = new System.Drawing.Point(972, 511);
            this.G10_btnCargarDatos.Name = "G10_btnCargarDatos";
            this.G10_btnCargarDatos.Size = new System.Drawing.Size(75, 23);
            this.G10_btnCargarDatos.TabIndex = 7;
            this.G10_btnCargarDatos.Text = "Datos";
            this.G10_btnCargarDatos.UseVisualStyleBackColor = true;
            // 
            // G10_lstProductos
            // 
            this.G10_lstProductos.FormattingEnabled = true;
            this.G10_lstProductos.ItemHeight = 16;
            this.G10_lstProductos.Location = new System.Drawing.Point(35, 37);
            this.G10_lstProductos.Name = "G10_lstProductos";
            this.G10_lstProductos.Size = new System.Drawing.Size(302, 180);
            this.G10_lstProductos.TabIndex = 1;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1395, 813);
            this.Controls.Add(this.G10_btnCargarDatos);
            this.Controls.Add(this.G10_btnGuardarProductos);
            this.Controls.Add(this.G10_btnGuardarClientes);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "EF_G10 Registro de clientes y productos";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.G10_dgvClientes)).EndInit();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button G10_btnRegistrarCliente;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button G10_btnRegistrarProducto;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox G10_txtCelular;
        private System.Windows.Forms.TextBox G10_txtDNI;
        private System.Windows.Forms.TextBox G10_txtApellidos;
        private System.Windows.Forms.TextBox G10_txtNombres;
        private System.Windows.Forms.TextBox G10_txtPrecio;
        private System.Windows.Forms.TextBox G10_txtCategoria;
        private System.Windows.Forms.TextBox G10_txtNombreProducto;
        private System.Windows.Forms.TextBox G10_txtCodigo;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.DataGridView G10_dgvClientes;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.ComboBox G10_cboClientes;
        private System.Windows.Forms.Label G10_lblTotalGastado;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button G10_btnAsignarProducto;
        private System.Windows.Forms.ComboBox G10_cboProductos;
        private System.Windows.Forms.Button G10_btnGuardarClientes;
        private System.Windows.Forms.Button G10_btnGuardarProductos;
        private System.Windows.Forms.Button G10_btnCargarDatos;
        private System.Windows.Forms.ListBox G10_lstProductos;
    }
}

