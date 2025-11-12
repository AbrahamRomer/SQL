using System;
using System.Windows.Forms;
using System.Drawing;

namespace SQL
{
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            // Configuración general del formulario
            this.Text = "Acerca de...";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ClientSize = new Size(420, 260);

            // ----- TÍTULO -----
            Label lblTitulo = new Label();
            lblTitulo.Text = "Sistema de Gestión de Ventas";
            lblTitulo.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(40, 30);
            this.Controls.Add(lblTitulo);

            // ----- VERSIÓN -----
            Label lblVersion = new Label();
            lblVersion.Text = "Versión 1.0";
            lblVersion.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            lblVersion.AutoSize = true;
            lblVersion.Location = new Point(40, 80);
            this.Controls.Add(lblVersion);

            // ----- AUTOR -----
            Label lblAutor = new Label();
            lblAutor.Text = "Desarrollado por: Moisés Abraham Romero Chávez";
            lblAutor.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            lblAutor.AutoSize = true;
            lblAutor.Location = new Point(40, 110);
            this.Controls.Add(lblAutor);

            // ----- COPYRIGHT -----
            Label lblDerechos = new Label();
            lblDerechos.Text = " 2025 - Todos los derechos reservados.";
            lblDerechos.Font = new Font("Segoe UI", 9, FontStyle.Italic);
            lblDerechos.AutoSize = true;
            lblDerechos.Location = new Point(40, 140);
            this.Controls.Add(lblDerechos);

            // ----- BOTÓN CERRAR -----
            Button btnCerrar = new Button();
            btnCerrar.Text = "Cerrar";
            btnCerrar.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnCerrar.Size = new Size(100, 35);
            btnCerrar.Location = new Point(150, 190);
            btnCerrar.BackColor = Color.FromArgb(52, 152, 219);
            btnCerrar.ForeColor = Color.White;
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.Click += (s, ev) => this.Close();
            this.Controls.Add(btnCerrar);
        }
    }
}
