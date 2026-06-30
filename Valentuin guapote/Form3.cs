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
    public partial class Form3 : Form
    {
        SqlConnection cn = new SqlConnection(
        @"Server=localhost;Database=InventarioPapeleria;Trusted_Connection=True;");

        public Form3()
        {
            InitializeComponent();
        }

        public void CargarDatos()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Categorias", cn);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }

        

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            cn.Open();

            SqlCommand cmd = new SqlCommand(
                "SELECT * FROM Categorias WHERE IdCategoria=@id", cn);

            cmd.Parameters.AddWithValue("@id", textBox1.Text);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                textBox2.Text = dr["NombreCategoria"].ToString();
            }
            else
            {
                MessageBox.Show("Categoría no encontrada");
            }

            dr.Close();
            cn.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            cn.Open();

            SqlCommand verificar = new SqlCommand(
                "SELECT COUNT(*) FROM Categorias WHERE IdCategoria=@id", cn);

            verificar.Parameters.AddWithValue("@id", textBox1.Text);

            int existe = Convert.ToInt32(verificar.ExecuteScalar());

            if (existe > 0)
            {
                SqlCommand actualizar = new SqlCommand(
                    "UPDATE Categorias SET NombreCategoria=@n WHERE IdCategoria=@id", cn);

                actualizar.Parameters.AddWithValue("@id", textBox1.Text);
                actualizar.Parameters.AddWithValue("@n", textBox2.Text);

                actualizar.ExecuteNonQuery();

                MessageBox.Show("Categoría actualizada");
            }
            else
            {
                SqlCommand guardar = new SqlCommand(
                    "INSERT INTO Categorias(NombreCategoria) VALUES(@n)", cn);

                guardar.Parameters.AddWithValue("@n", textBox2.Text);

                guardar.ExecuteNonQuery();

                MessageBox.Show("Categoría guardada");
            }

            cn.Close();

            CargarDatos();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            cn.Open();

            SqlCommand cmd = new SqlCommand(
                "DELETE FROM Categorias WHERE IdCategoria=@id", cn);

            cmd.Parameters.AddWithValue("@id", textBox1.Text);

            cmd.ExecuteNonQuery();

            cn.Close();

            CargarDatos();

            MessageBox.Show("Categoría eliminada");
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }
    }
}
