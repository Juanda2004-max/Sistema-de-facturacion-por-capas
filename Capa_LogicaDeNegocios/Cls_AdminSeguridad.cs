using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Capa_AccesoDatos;

namespace Capa_LogicaDeNegocios
{
    public class Cls_AdminSeguridad
    {
        //DEFINIMOS LOS ATRIBUTOS DE LA CLASE
        public int C_IdEmpledado { get; set; }
        public string C_StrUsuario { get; set; }
        public string C_StrClave { get; set; }
        public string C_StrUsuarioModifico { get; set; }

        Cls_Acceso_Datos AccesoDatos = new Cls_Acceso_Datos();

        public DataTable ConsultarEmpleados() 
        {
            string sentencia;

            try
            {
                sentencia = "select IdEmpleado, strNombre from TBLEMPLEADO";
                DataTable dt = new DataTable();
                dt = AccesoDatos.EjecutarConsulta(sentencia);
                return dt;
            }
            catch (Exception) 
            {
                return null;
            }
        }

        public DataTable Consulta_SeguridadEmpleado(int IdEmpleado) 
        {
            string sentencia = "";
            try 
            {
                sentencia = $"select StrUsuario,StrClave from TBLSEGURIDAD where IdEmpleado={IdEmpleado}";
                DataTable dt = new DataTable();
                dt = AccesoDatos.EjecutarConsulta(sentencia);
                return dt;

            }
            catch(Exception) 
            {
                return null; 
            }
        }

        public string EliminarSeguridadEmpleado()
        {
            string mensaje = "";
            try
            {
                //Creamos una estructura de tipo lista que tendra los parametros que necesitan
                //los procedimientos almacenados
                List<Cls_parametros> lst = new List<Cls_parametros>();

                //adicionamos el parametro que permite indicar el IdEmpleado que borraremos
                //contiene el nombre y el valor del parametro
                lst.Add(new Cls_parametros("@IdEmpleado", C_IdEmpledado));
                //ejecutamos el procedimiento y pasamos lst con los parametros y valores
                mensaje = AccesoDatos.Ejecutar_procedimiento("Eliminar_Seguridad", lst);
            }
            catch (Exception ex) 
            {
                mensaje = "FALLO BORRADO EN EMPLEADO" + ex.Message;
            }
            return mensaje;
        }

        public string ActualizarSeguridadEmpleado() 
        {
            string mensaje = "";
            try
            {
                //creamos el objeto lista qie tendra los nombres de parametros y valores
                List<Cls_parametros> lst = new List<Cls_parametros>();

                //adicionamos los parametros con nombre y valores al objeto creado lst
                lst.Add(new Cls_parametros("@IdEmpleado", C_IdEmpledado));
                lst.Add(new Cls_parametros("@StrUsuario", C_StrUsuario));
                lst.Add(new Cls_parametros("@StrClave", C_StrClave));
                lst.Add(new Cls_parametros("@DtmFechaModifica", DateTime.Now));
                lst.Add(new Cls_parametros("@StrUsuarioModifico", C_StrUsuarioModifico));

                //ejecutamos el procedimiento y pasamos lst con todos los parametros.
                mensaje = AccesoDatos.Ejecutar_procedimiento("actualizar_Seguridad", lst);

            }
            catch (Exception ex) 
            {
                mensaje = "FALLO LA ACTUALIZACION EMPLEADO" + ex.Message;
            }
            return mensaje;

        }

    }

    
}
