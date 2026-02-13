using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace InventarioDeProductos3
{
    public partial class intento2Inventario : Form
    {

        string conexion = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
        public intento2Inventario()
        {
            InitializeComponent();
        }

        private void intento2Inventario_Load(object sender, EventArgs e)
        {

        }


        private void CargarProductos()
        {
            using (SqlConnection con = new SqlConnection(conexion))
            {
                string query = "SELECT * FROM Productos";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(conexion))
            {
                string query = "INSERT INTO Productos (Producto, Precio, Stock) VALUES (@nombre,@precio,@stock)";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@producto", txtNombre.Text);
                cmd.Parameters.AddWithValue("@precio", decimal.Parse(txtPrecio.Text));
                cmd.Parameters.AddWithValue("@stock", int.Parse(txtStock.Text));

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            MessageBox.Show("Producto agregado");
            CargarProductos(); // 🔥 refresca el DataGridView
        }

        private void button2_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(conexion))
            {
                string query = "UPDATE Productos SET Precio=@precio, Stock=@stock WHERE Id=@id";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@precio", decimal.Parse(txtPrecio.Text));
                cmd.Parameters.AddWithValue("@stock", int.Parse(txtStock.Text));
                cmd.Parameters.AddWithValue("@prou", int.Parse(txtNombre.Text));
                cmd.Parameters.AddWithValue("@id", int.Parse(txtId.Text));

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            MessageBox.Show("Producto actualizado");
            CargarProductos();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(conexion))
            {
                string query = "DELETE FROM Productos WHERE Id=@id";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@id", int.Parse(txtId.Text));

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            MessageBox.Show("Producto eliminado");
            CargarProductos();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            CargarProductos();
        }
    }
}
