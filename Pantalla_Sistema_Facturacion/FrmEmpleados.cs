using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Capa_LogicaDeNegocios;

namespace Pantalla_Sistema_Facturacion
{
    public partial class FrmEmpleados : Form
    {
        public FrmEmpleados()
        {
            InitializeComponent();
        }

        public int IdEmpleado { get; set; }

        DataTable dt = new DataTable();
        Cls_Empleados Empleado = new Cls_Empleados();

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void FrmEmpleados_Load(object sender, EventArgs e)
        {
            llenar_combo(); //funcion para llenar combo con los valores de los roles
            if (IdEmpleado == 0) 
            {//Registro nuevo
                lblTitulo.Text = "INGRESO NUEVO EMPLEADO";// Solo cambiamos el titulo

            }
            else 
            {//Actualizar el regisro del id que recibe
                lblTitulo.Text = "MODIFICAR EMPLEADO";//Cambiamos el titulo
                llenar_campos();
            }
        }

        //llenamos el combo cboRol el cual mostrara la lista de roles
        private void llenar_combo() 
        {
            cboRol.DataSource = Empleado.ConsultarRol();//Invocamos el metodo consulta Rol
            cboRol.DisplayMember = "StrDescripcion";//Informacion del nombre del rol que se muestra al usuario
            cboRol.ValueMember = "IdRolEmpleado";//codigo interno que identifica el rol, este es el valor que se guarda luego en la tabla empleados
        }

        //consultamos por el Id el empleado que vamos a modificar y mostramos la informacion consultada
        private void llenar_campos() 
        {
            dt = Empleado.Consulta_Empleado(IdEmpleado);
            
            if (dt.Rows.Count > 0) 
            {
                foreach (DataRow row in dt.Rows) 
                {
                    txtNombreEmpleado.Text = row[1].ToString();
                    txtDocumento.Text = row[2].ToString();
                    txtDireccion.Text = row[3].ToString();
                    txtTelefono.Text = row[4].ToString();
                    txtEmail.Text = row[5].ToString();
                    // selecciona en la lista el rol de acuerdo al valor que se tiene en la tabla empleados
                    cboRol.SelectedValue = int.Parse(row[6].ToString());
                    dtmIngreso.Value = Convert.ToDateTime(row[7].ToString());
                    dtmRetiro.Value = Convert.ToDateTime(row[8].ToString());
                    txtDatosAdicionale.Text = row[9].ToString();
                }            
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            Guardar();
        }

        public void Guardar() 
        {
            string mensaje = "";
            if (Validar())
            {
               
                Empleado.C_IdEmpleado = IdEmpleado;
                Empleado.C_strNombre = txtNombreEmpleado.Text;
                Empleado.C_NumDocumento = double.Parse(txtDocumento.Text);
                Empleado.C_StrDireccion = txtDireccion.Text;
                Empleado.C_StrTelefono = txtTelefono.Text;
                Empleado.C_StrEmail = txtEmail.Text;
                Empleado.C_IdRolEmpleado = int.Parse(cboRol.SelectedValue.ToString());
                Empleado.C_DtmIngreso = dtmIngreso.Value.ToString("yyyy-MM-dd");
                Empleado.C_DtmRetiro = dtmRetiro.Value.ToString("yyyy-MM-dd");
                Empleado.C_strDatosAdicionales = txtDatosAdicionale.Text;
                Empleado.C_strUsuarioModifico = "javier";
                mensaje = Empleado.ActualizarEmpleado();
                MessageBox.Show(mensaje);
            }
        }

        //FUNCION QUE PERMITE VALIDAR LOS CAMPOS DEL FORMULARIO
        private Boolean Validar() 
        {
            Boolean errorCampos = true;
            if (txtNombreEmpleado.Text == string.Empty) 
            {
                MensajeError.SetError(txtNombreEmpleado, "debe ingresar el nombre del empleado");
                txtNombreEmpleado.Focus();
                errorCampos = false;
            }
            else 
            {
                MensajeError.SetError(txtNombreEmpleado, "");
            }

            if (txtDocumento.Text == "")
            {
                MensajeError.SetError(txtDocumento, "debe ingresar el documento");
                txtDocumento.Focus();
                errorCampos = false;

            }
            else 
            {
                MensajeError.SetError(txtDocumento, "");
            }

            if (!esNumerico(txtDocumento.Text)) 
            {
                MensajeError.SetError(txtDocumento, "el documento debe ser numerico");
                txtDocumento.Focus();
                return false;
            }

            MensajeError.SetError(txtDocumento, "");
            return errorCampos;

        }

        private bool esNumerico(string num) 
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

        private void materialRaisedButton1_Click(object sender, EventArgs e)
        {
            //verificamos si desea cerrar la ventana

            DialogResult Rta;
            Rta = MessageBox.Show("¿Desea salir de la edicion?", "MENSAJE DE ADVERTENCIA",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);

            if (Rta == DialogResult.OK) 
            {
                this.Close();
            }

        }
    }
}
