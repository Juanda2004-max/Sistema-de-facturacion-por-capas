using MaterialSkin.Controls;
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

namespace Pantalla_Sistema_Facturacion
{
    public partial class frmEditarCliente : Form
    {
        public frmEditarCliente()
        {
            InitializeComponent();
        }

        public int Idcliente { get; set; } // atributo que permite recibir como parametro cliente

        DataTable dt = new DataTable();
        Acceso_Datos Acceso = new Acceso_Datos();

        private void LLENAR_CLIENTE() 
        {
            if (Idcliente==0) 
            {
                //Es un registro nuevo
                lblTitulo.Text = "INGRESO NUEVO CLIENTE";
            }
            else 
            {
                //Actualizar el registro con el Id pasado
                string sentencia = $"select * from TBLCLIENTES where IdCliente = {IdCliente}"; // consulto el registro del IdCliente

                dt = Acceso.EjecutarComandoDatos(sentencia);
                foreach (DataRow row in dt.Rows) 
                {
                    //Llenamos los campos con el registro consultado

                    
                    txtNombreCliente.Text = row[1].ToString();
                    txtDocumento.Text = row[2].ToString();
                    txtDireccion.Text = row[3].ToString();
                    txtTelefono.Text = row[4].ToString();
                    txtEmail.Text = row[5].ToString();

                }
            }
        }

        private void frmEditarCliente_Load(object sender, EventArgs e)
        {
            LLENAR_CLIENTE();
        }


        //*********************ACTUALIZACIONES******************************
        //--funciones que permiten el ingreso , retiro y actualizaciones de la informacion de clientes en la base de datos
        public bool Guardar()
        {
            Boolean actualizado = false;
            
            if (Validar())
            {
                try
                {
                    Acceso_Datos Acceso = new Acceso_Datos();
                    string sentencia = $"Exec [actualizar_Cliente] '{Idcliente}','{txtNombreCliente.Text}',{txtDocumento.Text} ,'{txtDireccion.Text}','{txtTelefono.Text}', '{txtEmail.Text}','Javier','{DateTime.Now.ToShortDateString()}'" ;
                MessageBox.Show(Acceso.EjecutarComnado(sentencia));
                    actualizado = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("falló inserción: " + ex);
                    actualizado = false;
                }
            }
            return actualizado;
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


        private Boolean Validar()
        {
            Boolean errorCampos = true;
            if (txtNombreCliente.Text == string.Empty)
            {
                MensajeError.SetError(txtNombreCliente, "debeingresar el nombre del Cliente");
                txtNombreCliente.Focus();
                errorCampos = false;
            }
            else { MensajeError.SetError(txtNombreCliente, ""); }
            if (txtDocumento.Text == "")
            {
                MensajeError.SetError(txtDocumento, "debe ingresar el documento");
                txtDocumento.Focus();
                errorCampos = false;
            }
            else { MensajeError.SetError(txtDocumento, ""); }
            if (!esNumerico(txtDocumento.Text))
            {
                MensajeError.SetError(txtDocumento, "El Documento debe ser numerico");
                txtDocumento.Focus();

                return false;

            }

            MensajeError.SetError(txtDocumento,"");

            return errorCampos;
        }




        private void btnActualizar_Click(object sender, EventArgs e)
        {
            Guardar();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        

        private void materialLabel1_Click(object sender, EventArgs e)
        {
            
        }
    }
}
