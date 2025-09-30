using MaterialSkin;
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
    public partial class FrmProductos : Form
    {
        public FrmProductos()
        {
            InitializeComponent();
        }

        SqlConnection conexion;
        DataTable dt = new DataTable();
        Acceso_Datos Acceso = new Acceso_Datos();

        private void LLENAR_CLIENTE()
        {
            if (txtIdProducto == null)
            {
                //Es un registro nuevo
                lblTitulo.Text = "INGRESO NUEVO CLIENTE";

            }
            else
            {
                //Actualizar el registro con el Id pasado
                string sentencia = $"select * from TBLPRODUCTO where IdProducto = {txtIdProducto}"; // consulto el registro del IdCliente

                dt = Acceso.EjecutarComandoDatos(sentencia);
                foreach (DataRow row in dt.Rows)
                {
                    //Llenamos los campos con el registro consultado
                    txtIdProducto.Text = row[0].ToString();
                    txtNombreProducto.Text = row[1].ToString();
                    txtCodigoReferencia.Text = row[2].ToString();
                    txtPrecioCompra.Text = row[3].ToString();
                    txtPrecioVenta.Text = row[4].ToString();
                    txtCantiadStock.Text = row[8].ToString();
                    comboBox1.Text = row[5].ToString();
                    listBoxDetallesProducto.Text = row[6].ToString();


                }
            }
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
            if (txtNombreProducto.Text == string.Empty)
            {
                MensajeError.SetError(txtNombreProducto, "debe ingresar el nombre del Producto");
                txtNombreProducto.Focus();
                errorCampos = false;
            }
            else { MensajeError.SetError(txtNombreProducto, ""); }
           
            if (txtCodigoReferencia.Text == "")
            {
                MensajeError.SetError(txtCodigoReferencia, "debe ingresar el Codigo de referencia");
                txtCodigoReferencia.Focus();
                errorCampos = false;
            }
            else { MensajeError.SetError(txtCodigoReferencia, ""); }
           
            if (!esNumerico(txtCodigoReferencia.Text))
            {
                MensajeError.SetError(txtCodigoReferencia, "El Documento debe ser numerico");
                txtCodigoReferencia.Focus();

                return false;

            }

            MensajeError.SetError(txtIdProducto, "");

            return errorCampos;
        }

        public bool Guardar()
        {
            Boolean actualizado = false;

            if (Validar())
            {
                try
                {
                    Acceso_Datos Acceso = new Acceso_Datos();
                    string sentencia = $"Exec [actualizar_Producto] '{txtIdProducto.Text}','{txtNombreProducto.Text}','{txtCodigoReferencia.Text}' ,'{txtPrecioCompra.Text}','{txtPrecioVenta.Text}', '{comboBox1.Text}','{listBoxDetallesProducto.Text}','{txtRutaImagen.Text}','{txtCantiadStock.Text}','Javier','{DateTime.Now.ToShortDateString()}'";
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



        public void llenar_grid()
        {
            

            conexion = new SqlConnection("Data Source=DESKTOP-251LB08\\SQLEXPRESS;Initial Catalog=DBFACTURAS;Integrated Security=True");
            conexion.Open();

            string strConsulta = "select * from TBLPRODUCTO";

            SqlCommand commando = new SqlCommand(strConsulta, conexion);
            SqlDataReader datos = commando.ExecuteReader();

            while (datos.Read())
            {
                dataGridView1.Rows.Add(datos[0], datos[1], datos[2], datos[3], datos[4], datos[5], datos[6], datos[7], datos[8]);
            }

            conexion.Close();
        }

        private void lblTitulo_Click(object sender, EventArgs e)
        {

        }

        private void materialSingleLineTextField1_Click(object sender, EventArgs e)
        {

        }

        private void FrmProductos_Load(object sender, EventArgs e)
        {
            llenar_grid();

        }

        private void txtPrecioCompra_Click(object sender, EventArgs e)
        {

        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (txtBuscar.Text != "")
            {
                dataGridView1.Rows.Clear(); //limpiamos el contenido del datagrid

                //se crea sentencia de consulta con un parametro 
                string sentencia = $"select * from TBLPRODUCTO where StrNombre like '%{txtBuscar.Text}%' ";
                dt = Acceso.EjecutarComandoDatos(sentencia);


                foreach (DataRow row in dt.Rows)
                {
                    dataGridView1.Rows.Add(row[0], row[1], row[2], row[3], row[4], row[5], row[6], row[7], row[8]);
                }
                txtBuscar.Text = " ";
            }
            else
            {
                llenar_grid();
            }

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtRutaImagen_Click(object sender, EventArgs e)
        {

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            Guardar();
        }



        private void btnEliminar_Click(object sender, EventArgs e)
        {

            int posActual = dataGridView1.CurrentRow.Index;
            //identificamos si el boton presionado es el de borrar 
            if (MessageBox.Show($"Seguro de borrar el producto {dataGridView1[1, posActual].Value.ToString()}", "CONFIRMACION", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                //Invocamos el procedimiento almacenado de eliminar el cliente y pasamos como parametro Id Cliente
                int IdProducto = Convert.ToInt32(dataGridView1[0, posActual].Value.ToString());//leemos el datagrid el Id Cliente a borrar

                string sentencia = $"Exce Eliminar_Producto '{IdProducto}'";

                string Mensaje = Acceso.EjecutarComnado(sentencia);

                MessageBox.Show(Mensaje);
            }

        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            Guardar();
        }
    }
}
