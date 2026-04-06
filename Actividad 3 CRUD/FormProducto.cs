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
    public partial class FormProducto : Form
    {
        SqlConnection con = new SqlConnection("Data Source=DOMINGUEZ\\MSSQLSERVER01;Initial Catalog=ZapateriaDB;Integrated Security=True");

        public FormProducto()
        {
            InitializeComponent();
        }

        private void FormProducto_Load(object sender, EventArgs e)
        {
        
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text == "" || txtPrecio.Text == "")
            {
                MessageBox.Show("Completa los campos");
                return;
            }
            SqlCommand cmd = new SqlCommand("INSERT INTO Producto (Nombre, Precio, Talla, Categoria) VALUES (@n,@p,@t,@c)", con);

            cmd.Parameters.AddWithValue("@n", txtNombre.Text);
            cmd.Parameters.AddWithValue("@p", Convert.ToDecimal(txtPrecio.Text));
            cmd.Parameters.AddWithValue("@t", txtTalla.Text);
            cmd.Parameters.AddWithValue("@c", txtCategoria.Text);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Producto agregado correctamente");
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Producto", con);
            DataTable dt = new DataTable();

            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("DELETE FROM Producto WHERE Nombre=@n", con);
            cmd.Parameters.AddWithValue("@n", txtNombre.Text);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Producto eliminado");
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("UPDATE Producto SET Precio=@p, Talla=@t, Categoria=@c WHERE Nombre=@n", con);

            cmd.Parameters.AddWithValue("@n", txtNombre.Text);
            cmd.Parameters.AddWithValue("@p", Convert.ToDecimal(txtPrecio.Text));
            cmd.Parameters.AddWithValue("@t", txtTalla.Text);
            cmd.Parameters.AddWithValue("@c", txtCategoria.Text);

            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Producto actualizado correctamente");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
            btnMostrar.PerformClick();
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
   
            this.Hide();
        }
    }
}
