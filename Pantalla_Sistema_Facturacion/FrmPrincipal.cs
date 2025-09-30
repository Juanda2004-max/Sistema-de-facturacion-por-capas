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
using MaterialSkin;
using MaterialSkin.Controls;

namespace Pantalla_Sistema_Facturacion
{
    public partial class FrmPrincipal : MaterialForm
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {

        }

        private void btnClientes_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void Facturacion_Click(object sender, EventArgs e)
        {

        }

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnClientes_Click_1(object sender, EventArgs e)
        {
            frmListaClientes frmListaClientes = new frmListaClientes();
            AbrirForm(frmListaClientes);
        }

        public void AbrirForm(Form formHijo)
        {
            

            if (this.pnlContenedor.Controls.Count > 0)
                this.pnlContenedor.Controls.RemoveAt(0);
            formHijo.TopLevel = false;
            formHijo.FormBorderStyle = FormBorderStyle.None;
            formHijo.Dock = DockStyle.Fill;
            this.pnlContenedor.Controls.Add(formHijo);
            formHijo.Show();
        }

        private void btnEmpleados_Click(object sender, EventArgs e)
        {
            FrmAdminEmpleados frmAdminEmpleados = new FrmAdminEmpleados();
            AbrirForm(frmAdminEmpleados);
        }

        private void btnSeguridad_Click(object sender, EventArgs e)
        {
            FrmAdminSeguridad frmAdminSeguridad = new FrmAdminSeguridad();
            AbrirForm(frmAdminSeguridad);
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            FrmProductos frmProductos = new FrmProductos();
            AbrirForm(frmProductos);
        }
    }
}
