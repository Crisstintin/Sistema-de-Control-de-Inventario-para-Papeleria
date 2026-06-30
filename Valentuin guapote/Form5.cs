using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Valentuin_guapote
{
    public partial class Form5 : Form
    {
        SqlConnection cn = new SqlConnection(
        @"Server=localhost;Database=InventarioPapeleria;Trusted_Connection=True;");

        public Form5()
        {
            InitializeComponent();
        }

        public void CargarDatos()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Ventas", cn);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }

       

        // GUARDAR O MODIFICAR
        private void button1_Click(object sender, EventArgs e)
        {
            cn.Open();

            SqlCommand verificar = new SqlCommand(
                "SELECT COUNT(*) FROM Ventas WHERE IdVenta=@id", cn);

            verificar.Parameters.AddWithValue("@id", textBox1.Text);

            int existe = Convert.ToInt32(verificar.ExecuteScalar());

            if (existe > 0)
            {
                SqlCommand actualizar = new SqlCommand(
                    "UPDATE Ventas SET IdProducto=@p, Cantidad=@c, Fecha=@f WHERE IdVenta=@id", cn);

                actualizar.Parameters.AddWithValue("@id", textBox1.Text);
                actualizar.Parameters.AddWithValue("@p", int.Parse(textBox2.Text));
                actualizar.Parameters.AddWithValue("@c", int.Parse(textBox3.Text));
                actualizar.Parameters.AddWithValue("@f", dateTimePicker1.Value);

                actualizar.ExecuteNonQuery();

                MessageBox.Show("Venta actualizada");
            }
            else
            {
                SqlCommand guardar = new SqlCommand(
                    "INSERT INTO Ventas(IdProducto,Cantidad,Fecha) VALUES(@p,@c,@f)", cn);

                guardar.Parameters.AddWithValue("@p", int.Parse(textBox2.Text));
                guardar.Parameters.AddWithValue("@c", int.Parse(textBox3.Text));
                guardar.Parameters.AddWithValue("@f", dateTimePicker1.Value);

                guardar.ExecuteNonQuery();

                MessageBox.Show("Venta registrada");
            }

            cn.Close();

            CargarDatos();
        }

        // BUSCAR
        private void button2_Click(object sender, EventArgs e)
        {
            cn.Open();

            SqlCommand cmd = new SqlCommand(
                "SELECT * FROM Ventas WHERE IdVenta=@id", cn);

            cmd.Parameters.AddWithValue("@id", textBox1.Text);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                textBox2.Text = dr["IdProducto"].ToString();
                textBox3.Text = dr["Cantidad"].ToString();
                dateTimePicker1.Value = Convert.ToDateTime(dr["Fecha"]);
            }
            else
            {
                MessageBox.Show("Venta no encontrada");
            }

            dr.Close();
            cn.Close();
        }

        // ELIMINAR
        private void button3_Click(object sender, EventArgs e)
        {
            cn.Open();

            SqlCommand cmd = new SqlCommand(
                "DELETE FROM Ventas WHERE IdVenta=@id", cn);

            cmd.Parameters.AddWithValue("@id", textBox1.Text);

            cmd.ExecuteNonQuery();

            cn.Close();

            CargarDatos();

            MessageBox.Show("Venta eliminada");
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form5_Load_1(object sender, EventArgs e)
        {
            CargarDatos();
        }
    }
}
