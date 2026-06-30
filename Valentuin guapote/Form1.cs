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
    public partial class Form1 : Form
    {
        SqlConnection cn = new SqlConnection(
        @"Server=localhost;Database=InventarioPapeleria;Trusted_Connection=True;");

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            cn.Open();

            SqlCommand cmd = new SqlCommand(
            "SELECT * FROM Usuarios WHERE Usuario=@u AND Clave=@c", cn);

            cmd.Parameters.AddWithValue("@u", textBox1.Text);
            cmd.Parameters.AddWithValue("@c", textBox2.Text);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                Form2 menu = new Form2();
                menu.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos");
            }

            dr.Close();
            cn.Close();
        }
    }
}
