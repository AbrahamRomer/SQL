using System;
using System.Data;
using System.Windows.Forms;

namespace SQL
{
    public partial class Form5 : Form
    {
        // Nombre del usuario que inició sesión (puedes modificarlo si lo manejas en tu login)
        string usuarioActual = "admin";

        public Form5()
        {
            InitializeComponent();

            // Para ocultar las contraseñas
            textBox1.PasswordChar = '*';
            textBox2.PasswordChar = '*';
            textBox3.PasswordChar = '*';

            button1.Click += Button1_Click;
        }

        // ---------------------------------------------------------
        // BOTÓN CAMBIAR CONTRASEÑA
        // ---------------------------------------------------------
        private void Button1_Click(object sender, EventArgs e)
        {
            string actual = textBox1.Text.Trim();
            string nueva1 = textBox2.Text.Trim();
            string nueva2 = textBox3.Text.Trim();

            if (actual == "" || nueva1 == "" || nueva2 == "")
            {
                MessageBox.Show("Debe completar todos los campos.");
                return;
            }

            if (nueva1 != nueva2)
            {
                MessageBox.Show("Las nuevas contraseñas no coinciden.");
                return;
            }

            BD_SetGet.EstablecerConexion("server=localhost;uid=root;pwd=;database=bd_login");

            // VALIDAR CONTRASEÑA ACTUAL
            string sqlBuscar = $"SELECT * FROM tb_login WHERE usuario='{usuarioActual}' AND clave='{actual}'";

            DataTable tb = BD_SetGet.EjecutarOrdenSelect(sqlBuscar);

            if (tb.Rows.Count == 0)
            {
                MessageBox.Show("La contraseña actual es incorrecta.", "ERROR",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // ACTUALIZAR CONTRASEÑA
            string sqlUpdate = $"UPDATE tb_login SET clave='{nueva1}' WHERE usuario='{usuarioActual}'";

            BD_SetGet.EjecutarOrden(sqlUpdate);

            MessageBox.Show("Contraseña actualizada correctamente.", "ÉXITO",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Close();
        }

        private void Form5_Load(object sender, EventArgs e)
        {

        }
    }
}
