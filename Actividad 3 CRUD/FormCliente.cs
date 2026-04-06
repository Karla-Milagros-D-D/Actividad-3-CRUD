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


namespace Actividad_3_CRUD
{
    public partial class FormCliente : Form
    {
        SqlConnection con = new SqlConnection("Data Source=DOMINGUEZ\\MSSQLSERVER01;Initial Catalog=ZapateriaDB;Integrated Security=True");

        public FormCliente()
        {
            InitializeComponent();
        }

        private void FormCliente_Load(object sender, EventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("INSERT INTO Cliente VALUES (@n,@t,@c)", con);

            cmd.Parameters.AddWithValue("@n", txtNombre.Text);
            cmd.Parameters.AddWithValue("@t", txtTelefono.Text);
            cmd.Parameters.AddWithValue("@c", txtCorreo.Text);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Cliente agregado correctamente");
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Cliente", con);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("UPDATE Cliente SET Nombre=@n, Telefono=@t, Correo=@c WHERE IdCliente=@id", con);

            cmd.Parameters.AddWithValue("@n", txtNombre.Text);
            cmd.Parameters.AddWithValue("@t", txtTelefono.Text);
            cmd.Parameters.AddWithValue("@c", txtCorreo.Text);
            cmd.Parameters.AddWithValue("@id", txtId.Text);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Cliente modificado");
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("DELETE FROM Cliente WHERE IdCliente=@id", con);

            cmd.Parameters.AddWithValue("@id", txtId.Text);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Cliente eliminado");
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
