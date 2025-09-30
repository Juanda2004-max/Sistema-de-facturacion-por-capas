using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;


namespace Capa_AccesoDatos
{
 
    public class Cls_parametros 
    { 
        //DEFINIMOS PARAMETROS ATRIBUTOS
        public string Nombre { get; set; } // nombre del parametro
        public object Valor { get; set; } // valor parametro
        public SqlDbType TipoDato { get; set; } //tipo de dato
        public Int32 Tamaño { get; set; } //Longitud parametro
        public ParameterDirection Direccionparametro { get; set; } // direccion parametro, input , output

        //CONSTRUCTOR PARAMETROS ENTRADA 
        public Cls_parametros(string ObjNombre, object ObjValor) 
        {
            Nombre = ObjNombre;
            Valor = ObjValor;
            Direccionparametro = ParameterDirection.Input;

        } 

        //CONSTRUCTOR PARAMETROS SALIDA
        public Cls_parametros(string ObjNombre,SqlDbType ObjTipoDato, Int32 ObjTamaño) 
        {
            Nombre = ObjNombre;
            TipoDato = ObjTipoDato;
            Tamaño = ObjTamaño;
            Direccionparametro = ParameterDirection.Output;
        }
    }

    public class Cls_Acceso_Datos
    {
        SqlConnection conexion; // se define la variable para la conexion
        SqlCommand cmd; // se define la variable para realizar comandos en la BD
        SqlDataReader LectorDatos = null; // se utiliza para leer datos , suele ir acompañado de un objeto command que contiene la consulta 
        SqlDataAdapter da;// se utiliza como un puente entre el dataset y SQL Server para recuperar y guardar datos
        DataTable dt; // representa una tabla de datos relacionales en memoria 

        public string AbrirBd() 
        {
            string resultado = "";
            try //permite captura de un error en caso que se presente 
            {
                //creamos un objeto de tipo conexion a la base de datos y se pasa como parametro la cadena de conexion
                conexion = new SqlConnection("Data Source=DESKTOP-251LB08\\SQLEXPRESS;Initial Catalog=DBFACTURAS;Integrated Security=True");
                conexion.Open();
            }
            catch(Exception ex) // si hay error retomemos el siguiente mensaje
            {
                resultado = "ERROR : no se establecio conexion con la base de datos" + ex;

            }
            return resultado;
        }

        public string CerrarBd()
        {
            string resultado = "";

            try     
            {
                conexion.Close();
            }
            catch(Exception ex) 
            {
                resultado = "ERROR : fallo al cerrar la conexion" + ex;
            }
            return resultado;
        }


        public string Ejecutar_procedimiento(string procedimiento, List<Cls_parametros> lst) 
        {
            string salida = "";
            try 
            {
                int retornando;

                AbrirBd();
                //creamos el objeto comando con el nombre del procedimiento a ejecutar y la conexion
                SqlCommand comando = new SqlCommand(procedimiento, conexion);
                comando.CommandType = CommandType.StoredProcedure;

                //asignamos al comando los valores de los parametros recibidos en la variable lst
                if (lst != null)
                {
                    for (int i = 0; i < lst.Count; i++) //recorre la lista de parametros recibidos en lst
                    {
                        //analiza si el parametro es de entrada , osea que se lo enviamos a la BD
                        if (lst[i].Direccionparametro == ParameterDirection.Input)
                        {
                            //asignamos los valores con el nombre del parametro y el valor
                            comando.Parameters.AddWithValue(lst[i].Nombre, lst[i].Valor);
                        }

                        // identifica si el parametro es el que recibe el valor de filas afectadas en la base de datos
                        if (lst[i].Direccionparametro == ParameterDirection.Output)
                        {
                            comando.Parameters.Add(lst[i].Nombre, lst[i].TipoDato, lst[i].Tamaño).Direction = ParameterDirection.Output;
                        }
                    }
                }
                retornando = comando.ExecuteNonQuery(); //ejecutamos el procedimiento con sus parametros
                CerrarBd();

                if(retornando > 0) 
                {
                    salida = "Los datos fueron actualizados";
                }
                else 
                {
                    salida = "Los datos no fueron actualizados";
                }
            }
            catch(Exception ex) 
            {
                salida = "ERROR: Fallo la operacion: " + ex;
            }
            return salida;
        }


        //RECIBE UNA SENTENCIA SQL O UN PROCEDIMIENTO PARA UPDATE,INSERT Y DELETE , RETOMA MENSAJE INDICANDO SI SE ACTUALIZO O NO
        public string EjecutarComando(string sentencia) 
        {
            string salida = "";
            try 
            {
                int retornando;
                AbrirBd();
                cmd = new SqlCommand(sentencia, conexion); //Indicamos la sentencia a ejecutar y la conexion a la base de datos
                retornando = cmd.ExecuteNonQuery(); //en retornando recibe el Nro de filas afectadas
                CerrarBd();
                if (retornando > 0) 
                {
                    salida = "Los datos fueron Actualizados";
                }
                else 
                {
                    salida = "los datos no fueron Actualizados";
                }
            }
            catch (Exception ex) 
            {
                salida = "ERROR: fallo Operacion: " + ex;
            }
            return salida;
        }
        

        //METODO QUE PERMITE REALIZAR UNA CONSULTA EN UNA O VARIAS TABLAS
        //Y RETORNA UN CONJUNTO DE REGISTROS EN UN DATATABLE (IDEAL PARA LLENAR GRID Y LOS COMBOS)

        public DataTable EjecutarConsulta(string cmd) 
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
            catch (Exception) 
            {
                return null;
            }
        }
    }
}
