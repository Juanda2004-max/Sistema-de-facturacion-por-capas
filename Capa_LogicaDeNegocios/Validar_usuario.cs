using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Capa_AccesoDatos;

namespace Capa_LogicaDeNegocios
{
    public class Validar_usuario
    {
        //DEFINIMOS LOS ATRIBUTOS DE LA CLASE
        public string C_StrUsuario {  get; set; }
        public string C_StrClave { get; set; }
        public Int32 C_IdEmpleado { get; set; }
        public void ValidarUsuario() //metodo que valida el usuario, consulta en la BD el usuario y la clave
        {
            try
            {
                string sentencia = $"SELECT IdEmpleado FROM TBLSEGURIDAD WHERE StrUsuario= '{C_StrUsuario}' AND StrClave = '{C_StrClave}'";
                DataTable dt = new DataTable();
                Cls_Acceso_Datos Acceso = new Cls_Acceso_Datos(); // creamos un objeto con la clase acceso datos
                dt = Acceso.EjecutarConsulta(sentencia);

                foreach (DataRow row in dt.Rows)
                    C_IdEmpleado = int.Parse(row[0].ToString());// actualizamos el numero del id del cliente que se encontro en la BD

            }
            catch (Exception ex)
            {
                throw new Exception("Error en la consulta" + ex);
            }
        }
    }
}
