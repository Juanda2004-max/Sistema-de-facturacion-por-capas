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
    public partial class frmListaClientes : MaterialForm 
    {
        public void AbrirForm(Form formHijo)
        {
            if (this.Controls.Count > 0)
                this.Controls.RemoveAt(0);
            formHijo.TopLevel = false;
            formHijo.FormBorderStyle = FormBorderStyle.None;
            formHijo.Dock = DockStyle.Fill;
            this.Controls.Add(formHijo);
            formHijo.Show();
        }
        public frmListaClientes()
        {
            InitializeComponent();
        }
        SqlConnection conexion; // se define la variable para la conexion de tipo SqlConnection
        SqlCommand cmd; // se define la variable para realizar comandos de consulta
                        // SqlDataReader LectoreDatos = null;
        SqlDataAdapter da;
        DataTable dt;
        DataSet ds;
        Acceso_Datos Acceso = new Acceso_Datos(); //Creamos un objeto con la clase acceso_datos



        private void materialLabel1_Click(object sender, EventArgs e)
        {
           
        }


        private void btnEliminarC_Click(object sender, DataGridViewCellEventArgs e)
        {
            int posActual = dataGridView1.CurrentRow.Index;
            //identificamos si el boton presionado es el de borrar 
            if (MessageBox.Show($"Seguro de borrar al cliente {dataGridView1[1, posActual].Value.ToString()}", "CONFIRMACION", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                //Invocamos el procedimiento almacenado de eliminar el cliente y pasamos como parametro Id Cliente
                int IdCliente = Convert.ToInt32(dataGridView1[0, posActual].Value.ToString());//leemos el datagrid el Id Cliente a borrar

                string sentencia = $"Exce Eliminar_Cliente '{IdCliente}'";

                string Mensaje = Acceso.EjecutarComnado(sentencia);

                MessageBox.Show(Mensaje);
            }

        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        public void llenar_grid ()
        {
            dataGridView1.Rows.Clear();

            conexion = new SqlConnection("Data Source=DESKTOP-251LB08\\SQLEXPRESS;Initial Catalog=DBFACTURAS;Integrated Security=True");
            conexion.Open();

            string strConsulta = "select * from TBLCLIENTES";

            SqlCommand commando = new SqlCommand(strConsulta, conexion);
            SqlDataReader datos = commando.ExecuteReader();

            while (datos.Read())
            {
                dataGridView1.Rows.Add(datos[0], datos[1], datos[2], datos[3], datos[4]);
            }

            conexion.Close();
        }

        private void frmListaClientes_Load(object sender, EventArgs e)
        {
            llenar_grid();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            frmEditarCliente cliente = new frmEditarCliente();
            cliente.Idcliente = 0;

            cliente.ShowDialog();
            llenar_grid();
            
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (txtNombreCliente.Text != "")
            {
                dataGridView1.Rows.Clear(); //limpiamos el contenido del datagrid

                //se crea sentencia de consulta con un parametro 
                string sentencia = $"select * from TBLCLIENTES where strNombre like '%{txtNombreCliente.Text}%' "; 
                dt = Acceso.EjecutarComandoDatos(sentencia);


                foreach (DataRow row in dt.Rows) 
                {
                    dataGridView1.Rows.Add (row[0], row[1], row[2], row[3], row[4]); 
                }
                txtNombreCliente.Text = " ";
            }
            else 
            {
                llenar_grid();
            }


        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
       
            if (txtNombreCliente.Text != "" )
            {
                frmEditarCliente frmEditarCliente = new frmEditarCliente();
                frmEditarCliente.ShowDialog();
               
            }
            else
            {
                MessageBox.Show("Debe ingresar el Nombre del Cliente");
            }

            
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnEliminarCliente_Click(object sender, EventArgs e)
        {
            
            int posActual = dataGridView1.CurrentRow.Index;
            //identificamos si el boton presionado es el de borrar 
            if (MessageBox.Show($"Seguro de borrar al cliente {dataGridView1[1, posActual].Value.ToString()}", "CONFIRMACION", MessageBoxButtons.YesNo,MessageBoxIcon.Question ) == DialogResult.Yes) 
            {
                //Invocamos el procedimiento almacenado de eliminar el cliente y pasamos como parametro Id Cliente
                int IdCliente = Convert.ToInt32(dataGridView1[0 , posActual].Value.ToString());//leemos el datagrid el Id Cliente a borrar

                string sentencia = $"Exce Eliminar_Cliente '{IdCliente}'";

                string Mensaje = Acceso.EjecutarComnado(sentencia);

                MessageBox.Show(Mensaje);
            }

            
        }
    }

   

}
