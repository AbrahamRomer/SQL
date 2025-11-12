using System;
using System.Data;
using System.Windows.Forms;

namespace SQL
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();

            button1.Click += Button1_Click;

            CargarProductos();
        }

        // ---------------------------------------------------------
        // CARGAR PRODUCTOS DEL CATALOGO
        // ---------------------------------------------------------
        void CargarProductos()
        {
            BD_SetGet.EstablecerConexion("server=localhost;uid=root;pwd=;database=bd_ventas");

            string sql = "SELECT codigo, nombre, precio FROM Producto";
            DataTable tabla = BD_SetGet.EjecutarOrdenSelect(sql);

            dataGridView1.Rows.Clear();

            foreach (DataRow r in tabla.Rows)
            {
                dataGridView1.Rows.Add(
                    r["codigo"].ToString(),
                    r["nombre"].ToString(),
                    r["precio"].ToString()
                );
            }
        }

        // ---------------------------------------------------------
        // GUARDAR CAMBIOS INSERT / UPDATE / DELETE
        // ---------------------------------------------------------
        private void Button1_Click(object sender, EventArgs e)
        {
            BD_SetGet.EstablecerConexion("server=localhost;uid=root;pwd=;database=bd_ventas");

            // 1. ELIMINAR TODOS LOS PRODUCTOS (simplifica el guardado)
            string eliminarSQL = "DELETE FROM Producto";
            BD_SetGet.EjecutarOrden(eliminarSQL);

            // 2. INSERTAR TODO LO DEL DATAGRIDVIEW
            foreach (DataGridViewRow fila in dataGridView1.Rows)
            {
                if (fila.IsNewRow) continue;

                if (fila.Cells[0].Value == null ||
                    fila.Cells[1].Value == null ||
                    fila.Cells[2].Value == null)
                    continue;

                string cod = fila.Cells[0].Value.ToString();
                string nom = fila.Cells[1].Value.ToString();
                string precio = fila.Cells[2].Value.ToString();

                string sql = $"INSERT INTO Producto(codigo, nombre, precio) " +
                             $"VALUES('{cod}', '{nom}', {precio})";

                BD_SetGet.EjecutarOrden(sql);
            }

            MessageBox.Show("CATÁLOGO GUARDADO CORRECTAMENTE", "OK",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            CargarProductos(); // refrescar
        }

        private void Form4_Load(object sender, EventArgs e)
        {

        }
    }
}
