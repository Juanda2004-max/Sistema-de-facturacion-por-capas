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
using Capa_LogicaDeNegocios;

namespace Pantalla_Sistema_Facturacion
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }
        private string connectionString = "Data Source=DESKTOP-251LB08\\SQLEXPRESS;Initial Catalog=DBFACTURAS;Integrated Security=True";

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void BtnValidar_Click(object sender, EventArgs e)
        {
            string username = TxtUsuario.Text;
            string password = TxtPasword.Text;

            if (ValidarUsuario(username, password))
            {
                // Si el usuario es válido, abre el formulario principal
                FrmPrincipal principal = new FrmPrincipal();
                principal.Show();
                this.Hide();
            }
            else
            {
                // Si no es válido, muestra un mensaje de error
                MessageBox.Show("Usuario o clave no encontrados", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidarUsuario(string username, string password)
        {
            bool esValido = false;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    // Consulta para verificar las tablas TBLSEGURIDAD y TBLEMPLEADO
                    string query = @"SELECT COUNT(*) FROM TBLSEGURIDAD S 
                                     INNER JOIN TBLEMPLEADO E ON S.IdEmpleado = E.IdEmpleado 
                                     WHERE S.StrUsuario = @StrUsuario AND S.StrClave = @StrClave";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@StrUsuario", username);
                    command.Parameters.AddWithValue("@StrClave", password);

                    int count = (int)command.ExecuteScalar();

                    if (count > 0)
                    {
                        esValido = true;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al conectar con la base de datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            return esValido;
        }
    }
}
