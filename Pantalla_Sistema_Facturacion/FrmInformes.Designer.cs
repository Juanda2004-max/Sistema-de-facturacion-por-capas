namespace Pantalla_Sistema_Facturacion
{
    partial class FrmInformes
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitulo = new MaterialSkin.Controls.MaterialLabel();
            this.lblSeleccionInforme = new MaterialSkin.Controls.MaterialLabel();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.lblOrdenar = new MaterialSkin.Controls.MaterialLabel();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            this.lblFechaInicio = new MaterialSkin.Controls.MaterialLabel();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.materialLabel1 = new MaterialSkin.Controls.MaterialLabel();
            this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.btnPantalla = new MaterialSkin.Controls.MaterialRadioButton();
            this.btnPdf = new MaterialSkin.Controls.MaterialRadioButton();
            this.btnExcel = new MaterialSkin.Controls.MaterialRadioButton();
            this.btnGenerarInforme = new MaterialSkin.Controls.MaterialRaisedButton();
            this.btnSalir = new MaterialSkin.Controls.MaterialRaisedButton();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Depth = 0;
            this.lblTitulo.Font = new System.Drawing.Font("Roboto", 11F);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblTitulo.Location = new System.Drawing.Point(161, 18);
            this.lblTitulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(324, 19);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "GENERADOR DE INFORMES DE FACTURACION";
            // 
            // lblSeleccionInforme
            // 
            this.lblSeleccionInforme.AutoSize = true;
            this.lblSeleccionInforme.Depth = 0;
            this.lblSeleccionInforme.Font = new System.Drawing.Font("Roboto", 11F);
            this.lblSeleccionInforme.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblSeleccionInforme.Location = new System.Drawing.Point(21, 81);
            this.lblSeleccionInforme.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblSeleccionInforme.Name = "lblSeleccionInforme";
            this.lblSeleccionInforme.Size = new System.Drawing.Size(147, 19);
            this.lblSeleccionInforme.TabIndex = 1;
            this.lblSeleccionInforme.Text = "Selecione el informe";
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(193, 81);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(123, 21);
            this.comboBox1.TabIndex = 2;
            // 
            // lblOrdenar
            // 
            this.lblOrdenar.AutoSize = true;
            this.lblOrdenar.Depth = 0;
            this.lblOrdenar.Font = new System.Drawing.Font("Roboto", 11F);
            this.lblOrdenar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblOrdenar.Location = new System.Drawing.Point(380, 81);
            this.lblOrdenar.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblOrdenar.Name = "lblOrdenar";
            this.lblOrdenar.Size = new System.Drawing.Size(92, 19);
            this.lblOrdenar.TabIndex = 3;
            this.lblOrdenar.Text = "Ordenar Por:";
            // 
            // comboBox2
            // 
            this.comboBox2.FormattingEnabled = true;
            this.comboBox2.Location = new System.Drawing.Point(495, 79);
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.Size = new System.Drawing.Size(134, 21);
            this.comboBox2.TabIndex = 4;
            // 
            // lblFechaInicio
            // 
            this.lblFechaInicio.AutoSize = true;
            this.lblFechaInicio.Depth = 0;
            this.lblFechaInicio.Font = new System.Drawing.Font("Roboto", 11F);
            this.lblFechaInicio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblFechaInicio.Location = new System.Drawing.Point(37, 136);
            this.lblFechaInicio.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblFechaInicio.Name = "lblFechaInicio";
            this.lblFechaInicio.Size = new System.Drawing.Size(94, 19);
            this.lblFechaInicio.TabIndex = 5;
            this.lblFechaInicio.Text = "Fecha Inicio:";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(149, 136);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(126, 20);
            this.dateTimePicker1.TabIndex = 6;
            this.dateTimePicker1.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // materialLabel1
            // 
            this.materialLabel1.AutoSize = true;
            this.materialLabel1.Depth = 0;
            this.materialLabel1.Font = new System.Drawing.Font("Roboto", 11F);
            this.materialLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialLabel1.Location = new System.Drawing.Point(312, 136);
            this.materialLabel1.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel1.Name = "materialLabel1";
            this.materialLabel1.Size = new System.Drawing.Size(89, 19);
            this.materialLabel1.TabIndex = 7;
            this.materialLabel1.Text = "Fecha Final:";
            // 
            // dateTimePicker2
            // 
            this.dateTimePicker2.Location = new System.Drawing.Point(419, 136);
            this.dateTimePicker2.Name = "dateTimePicker2";
            this.dateTimePicker2.Size = new System.Drawing.Size(126, 20);
            this.dateTimePicker2.TabIndex = 8;
            // 
            // btnPantalla
            // 
            this.btnPantalla.AutoSize = true;
            this.btnPantalla.Depth = 0;
            this.btnPantalla.Font = new System.Drawing.Font("Roboto", 10F);
            this.btnPantalla.Location = new System.Drawing.Point(100, 208);
            this.btnPantalla.Margin = new System.Windows.Forms.Padding(0);
            this.btnPantalla.MouseLocation = new System.Drawing.Point(-1, -1);
            this.btnPantalla.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnPantalla.Name = "btnPantalla";
            this.btnPantalla.Ripple = true;
            this.btnPantalla.Size = new System.Drawing.Size(97, 30);
            this.btnPantalla.TabIndex = 9;
            this.btnPantalla.TabStop = true;
            this.btnPantalla.Text = "En pantalla";
            this.btnPantalla.UseVisualStyleBackColor = true;
            // 
            // btnPdf
            // 
            this.btnPdf.AutoSize = true;
            this.btnPdf.Depth = 0;
            this.btnPdf.Font = new System.Drawing.Font("Roboto", 10F);
            this.btnPdf.Location = new System.Drawing.Point(247, 208);
            this.btnPdf.Margin = new System.Windows.Forms.Padding(0);
            this.btnPdf.MouseLocation = new System.Drawing.Point(-1, -1);
            this.btnPdf.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnPdf.Name = "btnPdf";
            this.btnPdf.Ripple = true;
            this.btnPdf.Size = new System.Drawing.Size(50, 30);
            this.btnPdf.TabIndex = 10;
            this.btnPdf.TabStop = true;
            this.btnPdf.Text = "Pdf";
            this.btnPdf.UseVisualStyleBackColor = true;
            // 
            // btnExcel
            // 
            this.btnExcel.AutoSize = true;
            this.btnExcel.Depth = 0;
            this.btnExcel.Font = new System.Drawing.Font("Roboto", 10F);
            this.btnExcel.Location = new System.Drawing.Point(349, 208);
            this.btnExcel.Margin = new System.Windows.Forms.Padding(0);
            this.btnExcel.MouseLocation = new System.Drawing.Point(-1, -1);
            this.btnExcel.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Ripple = true;
            this.btnExcel.Size = new System.Drawing.Size(62, 30);
            this.btnExcel.TabIndex = 11;
            this.btnExcel.TabStop = true;
            this.btnExcel.Text = "Excel";
            this.btnExcel.UseVisualStyleBackColor = true;
            // 
            // btnGenerarInforme
            // 
            this.btnGenerarInforme.AutoSize = true;
            this.btnGenerarInforme.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnGenerarInforme.Depth = 0;
            this.btnGenerarInforme.Icon = null;
            this.btnGenerarInforme.Location = new System.Drawing.Point(98, 268);
            this.btnGenerarInforme.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnGenerarInforme.Name = "btnGenerarInforme";
            this.btnGenerarInforme.Primary = true;
            this.btnGenerarInforme.Size = new System.Drawing.Size(144, 36);
            this.btnGenerarInforme.TabIndex = 12;
            this.btnGenerarInforme.Text = "Generar Informe";
            this.btnGenerarInforme.UseVisualStyleBackColor = true;
            // 
            // btnSalir
            // 
            this.btnSalir.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnSalir.Depth = 0;
            this.btnSalir.Icon = null;
            this.btnSalir.Location = new System.Drawing.Point(403, 268);
            this.btnSalir.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Primary = true;
            this.btnSalir.Size = new System.Drawing.Size(142, 36);
            this.btnSalir.TabIndex = 13;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.Location = new System.Drawing.Point(67, 341);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(548, 173);
            this.listBox1.TabIndex = 14;
            // 
            // FrmInformes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.ClientSize = new System.Drawing.Size(675, 528);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnGenerarInforme);
            this.Controls.Add(this.btnExcel);
            this.Controls.Add(this.btnPdf);
            this.Controls.Add(this.btnPantalla);
            this.Controls.Add(this.dateTimePicker2);
            this.Controls.Add(this.materialLabel1);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.lblFechaInicio);
            this.Controls.Add(this.comboBox2);
            this.Controls.Add(this.lblOrdenar);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.lblSeleccionInforme);
            this.Controls.Add(this.lblTitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmInformes";
            this.Text = "FrmInformes";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private MaterialSkin.Controls.MaterialLabel lblTitulo;
        private MaterialSkin.Controls.MaterialLabel lblSeleccionInforme;
        private System.Windows.Forms.ComboBox comboBox1;
        private MaterialSkin.Controls.MaterialLabel lblOrdenar;
        private System.Windows.Forms.ComboBox comboBox2;
        private MaterialSkin.Controls.MaterialLabel lblFechaInicio;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private MaterialSkin.Controls.MaterialLabel materialLabel1;
        private System.Windows.Forms.DateTimePicker dateTimePicker2;
        private MaterialSkin.Controls.MaterialRadioButton btnPantalla;
        private MaterialSkin.Controls.MaterialRadioButton btnPdf;
        private MaterialSkin.Controls.MaterialRadioButton btnExcel;
        private MaterialSkin.Controls.MaterialRaisedButton btnGenerarInforme;
        private MaterialSkin.Controls.MaterialRaisedButton btnSalir;
        private System.Windows.Forms.ListBox listBox1;
    }
}