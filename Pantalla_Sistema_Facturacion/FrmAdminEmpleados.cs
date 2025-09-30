using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Capa_LogicaDeNegocios;

namespace Pantalla_Sistema_Facturacion
{
    public partial class FrmAdminEmpleados : Form
    {
        public FrmAdminEmpleados()
        {
            InitializeComponent();
        }

        DataTable dt = new DataTable();//data table para consultar datos
        Cls_Empleados empleado = new Capa_LogicaDeNegocios.Cls_Empleados();

        public int IdEmpleado { get; set; }

        private void llenar_grid() 
        {
            dgEmpleados.Rows.Clear();
            dt = empleado.Consulta_Empleado(IdEmpleado);

            if (dt.Rows.Count > 0) 
            {
                foreach (DataRow row in dt.Rows) 
                {
                    dgEmpleados.Rows.Add(row[0].ToString(), row[1].ToString(), row[2].ToString(), row[3].ToString(), row[4].ToString());
                }

            }
            else 
            {
                MessageBox.Show("No se encontraron registros");
            }
        }

        private void FrmAdminEmpleados_Load(object sender, EventArgs e)
        {
            llenar_grid();
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            if (TxtBuscar.Text != "") 
            {
                dgEmpleados.Rows.Clear();
                dt = empleado.Filtrar_Empleado(TxtBuscar.Text);

                if (dt.Rows.Count > 0) foreach (DataRow row in dt.Rows)
                        dgEmpleados.Rows.Add(row[0].ToString(), row[1].ToString(), row[2].ToString(), row[3].ToString(), row[4].ToString());
                else 
                {
                    MessageBox.Show("No se encontraron resgistros por la busqueda solicitada");
                    llenar_grid();
                }
            }
            else 
            {
                llenar_grid();
            }
            TxtBuscar.Text = "";
        }

        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            FrmEmpleados Empleado = new FrmEmpleados();//creamos el objeto del formulario para actualizar los datos empleados
            Empleado.IdEmpleado = 0;//parametro de id empleado , al pasar cero indica que es un nuevo registro
            Empleado.ShowDialog();//mostramos el formulario
            llenar_grid();// una vez actualizamos los datos cargamos de nuevo el grid para ver los cambios realizados

        }

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
