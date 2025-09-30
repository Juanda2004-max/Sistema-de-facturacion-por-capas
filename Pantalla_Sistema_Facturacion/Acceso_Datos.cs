using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pantalla_Sistema_Facturacion
{
    internal class Acceso_Datos
    {
        SqlConnection conexion; //se denfine la variable para la conexion tipo SqlConnection
        SqlCommand cmd; // se define la variable para realziar comandos en la BD 
        SqlDataReader LectorDatos = null;
        SqlDataReader dr;
        SqlDataAdapter da;
        DataTable dt;
        DataSet ds;

        public void AbrirBd() // metodo para arbir la base de datos
        {
            try //permite caputar de un error en caso de que se presente 
            {
                conexion = new SqlConnection("Data Source=DESKTOP-251LB08\\SQLEXPRESS;Initial " +
                    "Catalog=DBFACTURAS;Integrated Security=True");

                conexion.Open();//invocamos metodo para abri la base de datos

            }
            catch (Exception ex)
            {
                MessageBox.Show("fallo la conexion" + ex);
            }
        }


        public void CerrarBd() // metodo para cerrar la base de datos 
        {
            try // permite caputra de un error en caso que se presente
            {
                conexion.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("fallo cerrar conexion " + ex);
            }
        }

        public string EjecutarComnado(string sentencia)
        {
            string salida = "LOS DATOS SE ACTUALIZARON CORRECTAMENTE";

            try
            {
                int retornando;
                AbrirBd();
                cmd = new SqlCommand(sentencia, conexion);
                retornando = cmd.ExecuteNonQuery();//utilizado para update , delete , insert
                CerrarBd();
                if (retornando > 0)
                {
                    salida = "Los datos fueron actualizados";
                }
                else
                {
                    salida = "Los datos NO fueron actualizados";
                }
            }
            catch (Exception ex)
            {
                salida = "Fallo inserccion" + ex;
            }
            return salida;

        }

        public string ValidarUsuario(string StrUsuario, string StrClave)
        {
            try
            {
                string strEmpleado = "";

                string sentencia = $"select e.strNombre, e.IdRolEmpleado from TBLSEGURIDAD s JOIN TBLEMPLEADO e ON s.IdEmpleado = e.IdEmpleado where StrUsuario = '{StrUsuario}' and StrClave = '{StrClave}'";
                AbrirBd();
                cmd = new SqlCommand();
                // utilizamos las propiedades de SqlCommand esta es una forma extendidas con mas parámetros de control
                cmd.Connection = conexion;
                cmd.CommandText = sentencia;
                cmd.CommandType = CommandType.Text; // otros tipos son :CommandType.StoredProcedure CommandType.TableDirect
                cmd.CommandTimeout = 10;
                LectorDatos = cmd.ExecuteReader(); // ejecuta y retorna un conjunto de datos no actualizable
                while (LectorDatos.Read()) // recorremos los datos consultados
                {
                    strEmpleado = Convert.ToString(LectorDatos.GetValue(0));
                }
                if (LectorDatos != null) // cerramos el lector de datos
                {
                    LectorDatos.Close();
                }
                return strEmpleado;
            }
            catch (Exception ex)
            {
                MessageBox.Show("FALLA LECTURA: " + ex.Message);
                return "";
            }
        }


        public DataTable cargartabla(string tabla, string strCondicion)
        {
            try
            {
                AbrirBd();
                string Sql = "Select * from " + tabla + " " + strCondicion;
                da = new SqlDataAdapter(Sql, conexion);
                ds = new DataSet();
                da.Fill(ds, tabla);
                DataTable dt = new DataTable();
                dt = ds.Tables[tabla];
                CerrarBd();
                return dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERROR EN LA CONSULTA: " + ex.ToString());
                return null;
            }
        }

        // Método que permite consultar con una sentencia (select) o invocar un procedimiento almacenado
        public DataTable EjecutarComandoDatos(string cmd)
        {
            try
            {
                AbrirBd();
                da = new SqlDataAdapter(cmd, conexion);
                dt = new DataTable();
                da.Fill(dt);
                CerrarBd();
                return dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("FALLÓ OPERACIÓN: " + ex);
                return null;
            }

        }
    }
}
