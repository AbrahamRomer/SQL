using System;
using System.Data;
using System.Windows.Forms;

namespace SQL
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();

            // Asignar eventos
            comboBox1.SelectedIndexChanged += ComboBox1_SelectedIndexChanged;
            button1.Click += Button1_Click;

            // Cargar al iniciar
            CargarFacturas();
            CargarProductos();
        }

        // -----------------------------
        // CARGAR LISTA DE FACTURAS
        // -----------------------------
        void CargarFacturas()
        {
            BD_SetGet.EstablecerConexion("server=localhost;uid=root;pwd=;database=bd_ventas");

            string sql = "SELECT Codigo FROM Factura";
            DataTable tabla = BD_SetGet.EjecutarOrdenSelect(sql);

            comboBox1.Items.Clear();

            foreach (DataRow r in tabla.Rows)
            {
                comboBox1.Items.Add(r["Codigo"].ToString());
            }
        }

        // -----------------------------
        // CARGAR PRODUCTOS EN EL COMBO
        // -----------------------------
        void CargarProductos()
        {
            BD_SetGet.EstablecerConexion("server=localhost;uid=root;pwd=;database=bd_ventas");

            string sql = "SELECT Nombre FROM Producto"; // <-- correcto
            DataTable tabla = BD_SetGet.EjecutarOrdenSelect(sql);

            Column1.Items.Clear();

            foreach (DataRow r in tabla.Rows)
            {
                Column1.Items.Add(r["Nombre"].ToString());
            }
        }

        // -----------------------------
        // MOSTRAR DATOS DE FACTURA
        // -----------------------------
        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string codigo = comboBox1.Text;

            BD_SetGet.EstablecerConexion("server=localhost;uid=root;pwd=;database=bd_ventas");

            // Obtener datos principales
            string sql1 = $"SELECT Cliente, Fecha FROM Factura WHERE Codigo='{codigo}'";
            DataTable t1 = BD_SetGet.EjecutarOrdenSelect(sql1);

            if (t1.Rows.Count > 0)
            {
                richTextBox1.Text = $"CLIENTE: {t1.Rows[0]["Cliente"]}\n" +
                                    $"FECHA: {t1.Rows[0]["Fecha"]}";
            }

            // ✅ Corregido: columna 'Nombre' en lugar de 'Producto'
            string sql2 = $"SELECT Nombre AS producto, Cantidad FROM Producto WHERE Fk_Codigo='{codigo}'";
            DataTable t2 = BD_SetGet.EjecutarOrdenSelect(sql2);

            dataGridView1.DataSource = t2;

            // Calcular total para ProgressBar
            int total = 0;
            foreach (DataRow r in t2.Rows)
            {
                total += Convert.ToInt32(r["Cantidad"]);
            }

            progressBar1.Maximum = 100;
            progressBar1.Value = (total > 100) ? 100 : total;
        }

        // -----------------------------
        // GUARDAR NUEVA FACTURA
        // -----------------------------
        private void Button1_Click(object sender, EventArgs e)
        {
            string codigo = textBox1.Text;
            string cliente = textBox2.Text;
            string fecha = dateTimePicker1.Value.ToString("yyyy-MM-dd");

            BD_SetGet.EstablecerConexion("server=localhost;uid=root;pwd=;database=bd_ventas");

            // Guardar factura
            string sql1 = $"INSERT INTO Factura(Codigo, Cliente, Fecha) VALUES('{codigo}', '{cliente}', '{fecha}')";
            BD_SetGet.EjecutarOrden(sql1);

            // Guardar detalles
            foreach (DataGridViewRow fila in dataGridView2.Rows)
            {
                if (fila.IsNewRow) continue;

                string producto = fila.Cells[0].Value.ToString();
                string cantidad = fila.Cells[1].Value.ToString();

                if (producto == "" || cantidad == "") continue;

                string sql2 = $"INSERT INTO Producto(Nombre, Cantidad, Fk_Codigo) " +
                              $"VALUES('{producto}', {cantidad}, '{codigo}')";

                BD_SetGet.EjecutarOrden(sql2);
            }

            MessageBox.Show("Factura guardada correctamente", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Limpiar
            textBox1.Clear();
            textBox2.Clear();
            dataGridView2.Rows.Clear();

            // Recargar lista
            CargarFacturas();
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }
    }
}
