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

namespace Actividad_3_CRUD
{
    public partial class FormCompra : Form
    {
        SqlConnection con = new SqlConnection("Data Source=DOMINGUEZ\\MSSQLSERVER01;Initial Catalog=ZapateriaDB;Integrated Security=True");
        public FormCompra()
        {
            InitializeComponent();
        }

        private void FormCompra_Load(object sender, EventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("INSERT INTO Compra (IdCliente, IdProducto, Fecha) VALUES (@c,@p,@f)", con);

            cmd.Parameters.AddWithValue("@c", txtIdCliente.Text);
            cmd.Parameters.AddWithValue("@p", txtIdProducto.Text);
            cmd.Parameters.AddWithValue("@f", Convert.ToDateTime(txtFecha.Text));

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Compra registrada");
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Compra", con);
            DataTable dt = new DataTable();

            da.Fill(dt);
            dataGridView1.DataSource = dt;
          
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("DELETE FROM Compra WHERE IdProducto=@p", con);
            cmd.Parameters.AddWithValue("@p", txtIdProducto.Text);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Compra eliminada");
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("UPDATE Compra SET Fecha=@f WHERE IdProducto=@p", con);

            cmd.Parameters.AddWithValue("@p", txtIdProducto.Text);
            cmd.Parameters.AddWithValue("@f", Convert.ToDateTime(txtFecha.Text));

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Compra actualizada");
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();

        }
    }
    }
