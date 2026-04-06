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
    public partial class FormProveedor : Form
    {
        SqlConnection con = new SqlConnection("Data Source=DOMINGUEZ\\MSSQLSERVER01;Initial Catalog=ZapateriaDB;Integrated Security=True");
        public FormProveedor()
        {
            InitializeComponent();
        }

        private void FormProveedor_Load(object sender, EventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("INSERT INTO Proveedor VALUES (@n,@t)", con);

            cmd.Parameters.AddWithValue("@n", txtNombre.Text);
            cmd.Parameters.AddWithValue("@t", txtTelefono.Text);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Proveedor agregado correctamente");
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Proveedor", con);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("UPDATE Proveedor SET Nombre=@n, Telefono=@t WHERE IdProveedor=@id", con);

            cmd.Parameters.AddWithValue("@n", txtNombre.Text);
            cmd.Parameters.AddWithValue("@t", txtTelefono.Text);
            cmd.Parameters.AddWithValue("@id", txtId.Text);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Proveedor modificado");
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("DELETE FROM Proveedor WHERE IdProveedor=@id", con);

            cmd.Parameters.AddWithValue("@id", txtId.Text);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Proveedor eliminado");
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
