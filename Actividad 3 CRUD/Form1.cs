using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace Actividad_3_CRUD
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void pToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void bienvenidaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormBienvenida f = new FormBienvenida();
            f.Show();
        }

        private void clienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string pass = Interaction.InputBox(
       "Ingrese contraseña:", "Acceso restringido", "");

            if (pass == "1234")
            {
                FormCliente f = new FormCliente();
                f.Show();
            }
            else
            { MessageBox.Show("Acceso denegado"); 
            }
        }

        private void damasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormDamas f = new FormDamas();
            f.Show();
        }

        private void caballerosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormCaballeros f = new FormCaballeros();
            f.Show();
        }

        private void proveedorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormProveedor f = new FormProveedor();
            f.Show();
        }

        private void productoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormProducto fp = new FormProducto();
            fp.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void comprasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormCompra fc = new FormCompra();
            fc.Show();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
