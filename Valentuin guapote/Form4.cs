using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Valentuin_guapote
{
    public partial class Form4 : Form
    {
        SqlConnection cn = new SqlConnection(
        @"Server=localhost;Database=InventarioPapeleria;Trusted_Connection=True;");

        public Form4()
        {
            InitializeComponent();
        }

        public void CargarDatos()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Productos", cn);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            cn.Open();

            SqlCommand verificar = new SqlCommand(
                "SELECT COUNT(*) FROM Productos WHERE IdProducto=@id", cn);

            verificar.Parameters.AddWithValue("@id", textBox1.Text);

            int existe = Convert.ToInt32(verificar.ExecuteScalar());

            if (existe > 0)
            {
                SqlCommand actualizar = new SqlCommand(
                    "UPDATE Productos SET NombreProducto=@n, Precio=@p, Stock=@s, IdCategoria=@c WHERE IdProducto=@id", cn);

                actualizar.Parameters.AddWithValue("@id", textBox1.Text);
                actualizar.Parameters.AddWithValue("@n", textBox2.Text);
                actualizar.Parameters.AddWithValue("@p", decimal.Parse(textBox3.Text));
                actualizar.Parameters.AddWithValue("@s", int.Parse(textBox4.Text));
                actualizar.Parameters.AddWithValue("@c", int.Parse(textBox5.Text));

                actualizar.ExecuteNonQuery();

                MessageBox.Show("Producto actualizado");
            }
            else
            {
                SqlCommand guardar = new SqlCommand(
                    "INSERT INTO Productos(NombreProducto,Precio,Stock,IdCategoria) VALUES(@n,@p,@s,@c)", cn);

                guardar.Parameters.AddWithValue("@n", textBox2.Text);
                guardar.Parameters.AddWithValue("@p", decimal.Parse(textBox3.Text));
                guardar.Parameters.AddWithValue("@s", int.Parse(textBox4.Text));
                guardar.Parameters.AddWithValue("@c", int.Parse(textBox5.Text));

                guardar.ExecuteNonQuery();

                MessageBox.Show("Producto guardado");
            }

            cn.Close();

            CargarDatos();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            cn.Open();

            SqlCommand cmd = new SqlCommand(
                "SELECT * FROM Productos WHERE IdProducto=@id", cn);

            cmd.Parameters.AddWithValue("@id", textBox1.Text);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                textBox2.Text = dr["NombreProducto"].ToString();
                textBox3.Text = dr["Precio"].ToString();
                textBox4.Text = dr["Stock"].ToString();
                textBox5.Text = dr["IdCategoria"].ToString();
            }
            else
            {
                MessageBox.Show("Producto no encontrado");
            }

            dr.Close();
            cn.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            cn.Open();

            SqlCommand cmd = new SqlCommand(
                "DELETE FROM Productos WHERE IdProducto=@id", cn);

            cmd.Parameters.AddWithValue("@id", textBox1.Text);

            cmd.ExecuteNonQuery();

            cn.Close();

            CargarDatos();

            MessageBox.Show("Producto eliminado");
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
