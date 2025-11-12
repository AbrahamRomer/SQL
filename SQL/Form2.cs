using System;
using System.Data;
using System.Windows.Forms;

namespace SQL
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();

            // Asignamos evento del botón
            button1.Click += Button1_Click;

            // PasswordChar para ocultar la contraseña
            textBox2.PasswordChar = '*';
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            // Cadena de conexión a MySQL
            string cx = "server=localhost;uid=root;pwd=;database=bd_login";

            // Inicializamos conexión
            BD_SetGet.EstablecerConexion(cx);

            // Consulta SQL
            string orden = $"SELECT * FROM tb_login " +
                           $"WHERE usuario='{textBox1.Text}' AND clave='{textBox2.Text}'";

            // Ejecutamos SELECT
            DataTable tb = BD_SetGet.EjecutarOrdenSelect(orden);

            // Validar credenciales
            if (tb.Rows.Count > 0)
            {
                // Credenciales correctas
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                // Credenciales incorrectas
                MessageBox.Show("Usuario o contraseña incorrectos",
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);

                textBox1.Clear();
                textBox2.Clear();
                textBox1.Focus();
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
