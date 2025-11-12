using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

class BD_SetGet
{
    private static MySqlConnection conn;
    private static MySqlCommand comm;
    private static MySqlDataAdapter adapt;

    // 🔹 Conexión por defecto a la base bd_ventas
    private static string cadenaConexion =
        "server=localhost;database=bd_ventas;uid=root;pwd=;";

    public static bool EstablecerConexion(string cx = null)
    {
        try
        {
            if (cx == null) cx = cadenaConexion;

            conn = new MySqlConnection(cx);
        }
        catch (Exception e)
        {
            MessageBox.Show(e.Message, "Error de conexión",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
        return true;
    }

    public static DataTable EjecutarOrdenSelect(string orden)
    {
        DataTable table = new DataTable();

        try
        {
            if (conn.State == ConnectionState.Closed)
                conn.Open();

            comm = new MySqlCommand(orden, conn);
            adapt = new MySqlDataAdapter(comm);
            adapt.Fill(table);

            conn.Close();
        }
        catch (Exception e)
        {
            MessageBox.Show("Error SELECT: " + e.Message);
            if (conn.State == ConnectionState.Open)
                conn.Close();
        }

        return table;
    }

    public static int EjecutarOrden(string orden)
    {
        int n = 0;

        try
        {
            if (conn.State == ConnectionState.Closed)
                conn.Open();

            comm = new MySqlCommand(orden, conn);
            n = comm.ExecuteNonQuery();

            conn.Close();
        }
        catch (Exception e)
        {
            MessageBox.Show("Error SQL: " + e.Message);
            if (conn.State == ConnectionState.Open)
                conn.Close();
        }

        return n;
    }
}
