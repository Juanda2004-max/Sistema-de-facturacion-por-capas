using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Capa_AccesoDatos;
using System.Data;

namespace Capa_LogicaDeNegocios
{
    public class Cls_Empleados
    {
        //DEFINIMOS LOS ATRIBUTOS DE LA CLASE
        public int C_IdEmpleado { get; set; }
        public string C_strNombre { get; set; }
        public double C_NumDocumento { get; set; }
        public string C_StrDireccion { get; set; }
        public string C_StrTelefono { get; set; }
        public string C_StrEmail { get; set; }
        public int C_IdRolEmpleado { get; set; }
        public string C_DtmIngreso { get; set; }
        public string C_DtmRetiro   { get; set; }
        public string C_strDatosAdicionales { get; set; }
        public string C_strUsuarioModifico { get; set; }

        Cls_Acceso_Datos Acceso_Datos = new Cls_Acceso_Datos();

        // consultamos todos los datos de la tabla empleados 

        public DataTable Consulta_Empleado(int IdEmpleado) 
        {
            string sentencia;
            try
            {
                sentencia = "Select * from TBLEMPLEADO";
                DataTable dt = new DataTable();
                dt = Acceso_Datos.EjecutarConsulta(sentencia);
                return dt;
            }
            catch (Exception) 
            {
                return null;
            }
        }

        //Creamos el método Filtrar_Empleado, este nos permite pasar un parámetro filtro 
        // el cual nos facilita buscar los nombres de empleados que cumplen con el valor digitado.

        public DataTable Filtrar_Empleado(String filtro) 
        {
            string sentencia;

            try
            {
                sentencia = $"Select * from tblempleado where strnombre like '%{filtro}%'";
                DataTable dt = new DataTable();
                dt = Acceso_Datos.EjecutarConsulta(sentencia);
                return dt;
            }
            catch (Exception) 
            {
                return null;
            }
        }

        //El siguiente método realiza la consulta de todos los registros de la tabla TBLROLES y con
        //esta información llenamos el combo para indicar el rol del empleado

        public DataTable ConsultarRol() 
        {
            string sentencia;
            try
            {
                sentencia = "Select * from TBLROLES";
                DataTable dt = new DataTable();
                dt = Acceso_Datos.EjecutarConsulta(sentencia);
                return dt;
            }
            catch (Exception) 
            {
                return null;
            }
        }


        //Metodo de eliminación de un registro de un empleado específico.

        public string EliminarEmpleado() 
        {
            string mensaje = "";
            try
            {
                //creamos una estructura de tipo lista que tendra los parametros que necesitan los procedimientos almacenados
                List<Cls_parametros> lst = new List<Cls_parametros>();

                //adicionalmente creamos un parametro que permite indicar el IdEmpleado que borraremos
                //contiene el nombre y el valor del parametro 
                lst.Add(new Cls_parametros("@IdEmpleado", C_IdEmpleado));

                //ejecutamos el procedimiento y pasamos lst con los parametros y valores
                mensaje = Acceso_Datos.Ejecutar_procedimiento("eliminar_Empleado", lst);

            }
            catch (Exception ex) 
            {
                mensaje = "FALLO BORRADO DEL EMPLEADO" + ex.Message;
            }
            return mensaje;
        }

        //metodo que permite tanto insertar como actualizar los datos de un empleado
        public string ActualizarEmpleado()
        {
            string mensaje = "";

            try 
            {
                List<Cls_parametros> lst = new List<Cls_parametros>(); //obtiene los parametros y valores 

                //adicionamos los parametros con nomobre y valores al objeto creado lst
                lst.Add(new Cls_parametros("@IdEmpleado",C_IdEmpleado));
                lst.Add(new Cls_parametros("@strNombre",C_strNombre));
                lst.Add(new Cls_parametros("@NumDocumento",C_NumDocumento));
                lst.Add(new Cls_parametros("@strDireccion",C_StrDireccion));
                lst.Add(new Cls_parametros("@strTelefono",C_StrTelefono));
                lst.Add(new Cls_parametros("@strEmail",C_StrEmail));
                lst.Add(new Cls_parametros("@IdRolEmpleado",C_IdRolEmpleado));
                lst.Add(new Cls_parametros("@DtmIngreso",C_DtmIngreso));
                lst.Add(new Cls_parametros("DtmRetiro",C_DtmRetiro));
                lst.Add(new Cls_parametros("strDatosAdicionales",C_strDatosAdicionales));
                lst.Add(new Cls_parametros("DtmFechaModifica",DateTime.Now));
                lst.Add(new Cls_parametros("strUsuarioModifica",C_strUsuarioModifico));

                //Ejecutamos el procedimiento y pasamos lst con todos los parametros
                mensaje = Acceso_Datos.Ejecutar_procedimiento("Actualizar_Empleado", lst);
            }
            catch(Exception ex) 
            {
                mensaje = "FALLO LA ACTUALIZACION EMPLEADO " + ex.Message;
            }
            return mensaje;
        }
    }

}
