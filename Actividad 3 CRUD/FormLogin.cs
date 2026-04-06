using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Actividad_3_CRUD
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text == "1234")
            {
                FormProducto f = new FormProducto();
                f.Show();

                // Mejor cerrar en lugar de ocultar
                this.Close();
            }
            else
            {
                MessageBox.Show("Contraseña incorrecta");
            }
        }
    }
 }


