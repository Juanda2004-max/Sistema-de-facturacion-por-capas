using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Capa_LogicaDeNegocios;

namespace Pantalla_Sistema_Facturacion
{
    public partial class FrmAdminSeguridad : Form
    {
        public FrmAdminSeguridad()
        {
            InitializeComponent();
        }

        DataTable dt = new DataTable();
        Cls_AdminSeguridad SeguridadEmpleado = new Cls_AdminSeguridad();

        private void llenar_combo_Empleados()
        {
            cboEmpleado.DataSource = SeguridadEmpleado.ConsultarEmpleados();
            cboEmpleado.DisplayMember = "strNombre";
            cboEmpleado.ValueMember = "IdEmpleado";
        }

        private Boolean Validar() 
        {
            Boolean errorCampos = true;
            if (txtUsuario.Text == string.Empty)
            {
                MensajeError.SetError(txtUsuario, "debe ingresar un valor de Usuario");
                txtUsuario.Focus();
                errorCampos = false;
            }
            else { MensajeError.SetError(txtUsuario, ""); }
            if (txtClave.Text == "")
            {
                MensajeError.SetError(txtClave, "Debe ingresar un valor de cédula");
                txtClave.Focus();
                errorCampos = false;
            }
            else { MensajeError.SetError(txtClave, ""); }
            return errorCampos;
  
        }

        //metodo para validar si los valores son numericos
        private bool IsNumeric(string num)
        {
            try
            {
                double x = Convert.ToDouble(num);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        // función que permite guardar los datos de ingreso a un usuario
        public void Guardar()
        {
            string mensaje = "";
            if (Validar())
            {
                SeguridadEmpleado.C_IdEmpledado = int.Parse(cboEmpleado.SelectedValue.ToString());
                SeguridadEmpleado.C_StrUsuario = txtUsuario.Text;
                SeguridadEmpleado.C_StrClave = txtClave.Text;
                SeguridadEmpleado.C_StrUsuarioModifico = "javier";
                mensaje = SeguridadEmpleado.ActualizarSeguridadEmpleado(); //invocamos el metodo actualizar
                MessageBox.Show(mensaje);
            }
            txtUsuario.Text = "";
            txtClave.Text = "";
         
        }


        // función que permite eliminar los datos de ingreso de un usuario
        public void Eliminar()
        {
            //preguntamos si esta seguro de borrar el registro
            if (MessageBox.Show($"ESTA SEGURO DE BORRAR EL REGISTRO DE: \n {cboEmpleado.Text}", "CONFIRMACION",
                MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.Yes) 
            {
                //Pasamos el parametro del IdEmpleado que vamos a modificar 
                SeguridadEmpleado.C_IdEmpledado = int.Parse(cboEmpleado.SelectedValue.ToString());

                string mensaje = SeguridadEmpleado.EliminarSeguridadEmpleado();//ejecutamos el borrado
                if (mensaje != "")

                    MessageBox.Show(mensaje);

                else
                    MessageBox.Show($"BORRANDO EL REGISTRO");
                txtClave.Text = "";
                txtUsuario.Text = "";
                

               

            }

    
        }

        // función que permite consultar los datos de ingreso de un usuario
        public void Consultar()
        {

            int IdEmpleado = int.Parse(cboEmpleado.SelectedValue.ToString());
            dt = SeguridadEmpleado.Consulta_SeguridadEmpleado(IdEmpleado);// CONSULTAMOS EL EMPLEADO CON UN ID ESPECIFICO

            if (dt.Rows.Count > 0)
            {
                txtUsuario.Text = dt.Rows[0].ToString();
                txtClave.Text = dt.Rows[0].ToString();
            }
            else
            {
                txtUsuario.Text = "";
                txtClave.Text = "";
                MessageBox.Show("No se le ah asignado usuario y clave a este empleado");
              
            }
        }




        private void lblTitulo_Click(object sender, EventArgs e)
        {

        }

        private void FrmAdminSeguridad_Load(object sender, EventArgs e)
        {
            llenar_combo_Empleados();
        }

        private void materialSingleLineTextField1_Click(object sender, EventArgs e)
        {

        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            Guardar();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            Eliminar();
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            Consultar();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            //verificamos si desea cerrar la ventana
            DialogResult Rta;
            Rta = MessageBox.Show("Desea salir de la edición ?", "MENSAJE DE ADVERTENCIA",
           MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            if (Rta == DialogResult.OK)
            {
                this.Close();
            }
        }
    }
}
