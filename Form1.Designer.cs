namespace Laboratorio_de_repaso__3
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.textBoxDpi = new System.Windows.Forms.TextBox();
            this.textBoxNombre = new System.Windows.Forms.TextBox();
            this.textBoxApellido = new System.Windows.Forms.TextBox();
            this.labelDpi = new System.Windows.Forms.Label();
            this.labelNombre = new System.Windows.Forms.Label();
            this.labelApellido = new System.Windows.Forms.Label();
            this.textBoxNumeroCasa = new System.Windows.Forms.TextBox();
            this.textBoxDpiDueno = new System.Windows.Forms.TextBox();
            this.labelNumeroCasa = new System.Windows.Forms.Label();
            this.labelDpiDueno = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tabPageReporte = new System.Windows.Forms.TabPage();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.buttonReporte = new System.Windows.Forms.Button();
            this.buttonGuardarDatos = new System.Windows.Forms.Button();
            this.buttonGuardarPropietario = new System.Windows.Forms.Button();
            this.numericUpDownCuotaMantenimiento = new System.Windows.Forms.NumericUpDown();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPageReporte.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownCuotaMantenimiento)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPageReporte);
            this.tabControl1.Location = new System.Drawing.Point(11, 9);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(783, 434);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.buttonGuardarDatos);
            this.tabPage1.Controls.Add(this.labelApellido);
            this.tabPage1.Controls.Add(this.labelNombre);
            this.tabPage1.Controls.Add(this.labelDpi);
            this.tabPage1.Controls.Add(this.textBoxApellido);
            this.tabPage1.Controls.Add(this.textBoxNombre);
            this.tabPage1.Controls.Add(this.textBoxDpi);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(775, 405);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Datos";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.numericUpDownCuotaMantenimiento);
            this.tabPage2.Controls.Add(this.buttonGuardarPropietario);
            this.tabPage2.Controls.Add(this.label1);
            this.tabPage2.Controls.Add(this.labelDpiDueno);
            this.tabPage2.Controls.Add(this.labelNumeroCasa);
            this.tabPage2.Controls.Add(this.textBoxDpiDueno);
            this.tabPage2.Controls.Add(this.textBoxNumeroCasa);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(775, 405);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Datos del propietario";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // textBoxDpi
            // 
            this.textBoxDpi.Location = new System.Drawing.Point(249, 91);
            this.textBoxDpi.Name = "textBoxDpi";
            this.textBoxDpi.Size = new System.Drawing.Size(237, 22);
            this.textBoxDpi.TabIndex = 0;
            // 
            // textBoxNombre
            // 
            this.textBoxNombre.Location = new System.Drawing.Point(250, 166);
            this.textBoxNombre.Name = "textBoxNombre";
            this.textBoxNombre.Size = new System.Drawing.Size(236, 22);
            this.textBoxNombre.TabIndex = 1;
            // 
            // textBoxApellido
            // 
            this.textBoxApellido.Location = new System.Drawing.Point(250, 234);
            this.textBoxApellido.Name = "textBoxApellido";
            this.textBoxApellido.Size = new System.Drawing.Size(236, 22);
            this.textBoxApellido.TabIndex = 2;
            // 
            // labelDpi
            // 
            this.labelDpi.AutoSize = true;
            this.labelDpi.Location = new System.Drawing.Point(190, 97);
            this.labelDpi.Name = "labelDpi";
            this.labelDpi.Size = new System.Drawing.Size(29, 16);
            this.labelDpi.TabIndex = 3;
            this.labelDpi.Text = "DPI";
            // 
            // labelNombre
            // 
            this.labelNombre.AutoSize = true;
            this.labelNombre.Location = new System.Drawing.Point(176, 172);
            this.labelNombre.Name = "labelNombre";
            this.labelNombre.Size = new System.Drawing.Size(56, 16);
            this.labelNombre.TabIndex = 4;
            this.labelNombre.Text = "Nombre";
            // 
            // labelApellido
            // 
            this.labelApellido.AutoSize = true;
            this.labelApellido.Location = new System.Drawing.Point(175, 237);
            this.labelApellido.Name = "labelApellido";
            this.labelApellido.Size = new System.Drawing.Size(57, 16);
            this.labelApellido.TabIndex = 5;
            this.labelApellido.Text = "Apellido";
            // 
            // textBoxNumeroCasa
            // 
            this.textBoxNumeroCasa.Location = new System.Drawing.Point(267, 66);
            this.textBoxNumeroCasa.Name = "textBoxNumeroCasa";
            this.textBoxNumeroCasa.Size = new System.Drawing.Size(214, 22);
            this.textBoxNumeroCasa.TabIndex = 0;
            // 
            // textBoxDpiDueno
            // 
            this.textBoxDpiDueno.Location = new System.Drawing.Point(267, 148);
            this.textBoxDpiDueno.Name = "textBoxDpiDueno";
            this.textBoxDpiDueno.Size = new System.Drawing.Size(214, 22);
            this.textBoxDpiDueno.TabIndex = 1;
            // 
            // labelNumeroCasa
            // 
            this.labelNumeroCasa.AutoSize = true;
            this.labelNumeroCasa.Location = new System.Drawing.Point(119, 69);
            this.labelNumeroCasa.Name = "labelNumeroCasa";
            this.labelNumeroCasa.Size = new System.Drawing.Size(107, 16);
            this.labelNumeroCasa.TabIndex = 3;
            this.labelNumeroCasa.Text = "Numero de casa";
            // 
            // labelDpiDueno
            // 
            this.labelDpiDueno.AutoSize = true;
            this.labelDpiDueno.Location = new System.Drawing.Point(119, 151);
            this.labelDpiDueno.Name = "labelDpiDueno";
            this.labelDpiDueno.Size = new System.Drawing.Size(92, 16);
            this.labelDpiDueno.TabIndex = 4;
            this.labelDpiDueno.Text = "DPI del dueño";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(99, 237);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(137, 16);
            this.label1.TabIndex = 5;
            this.label1.Text = "Cuota de Manteniento";
            // 
            // tabPageReporte
            // 
            this.tabPageReporte.Controls.Add(this.buttonReporte);
            this.tabPageReporte.Controls.Add(this.dataGridView1);
            this.tabPageReporte.Location = new System.Drawing.Point(4, 25);
            this.tabPageReporte.Name = "tabPageReporte";
            this.tabPageReporte.Size = new System.Drawing.Size(775, 405);
            this.tabPageReporte.TabIndex = 2;
            this.tabPageReporte.Text = "Reporte";
            this.tabPageReporte.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(11, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(749, 330);
            this.dataGridView1.TabIndex = 0;
            // 
            // buttonReporte
            // 
            this.buttonReporte.Location = new System.Drawing.Point(288, 361);
            this.buttonReporte.Name = "buttonReporte";
            this.buttonReporte.Size = new System.Drawing.Size(189, 30);
            this.buttonReporte.TabIndex = 1;
            this.buttonReporte.Text = "Agregar reporte";
            this.buttonReporte.UseVisualStyleBackColor = true;
            this.buttonReporte.Click += new System.EventHandler(this.button1_Click);
            // 
            // buttonGuardarDatos
            // 
            this.buttonGuardarDatos.Location = new System.Drawing.Point(258, 308);
            this.buttonGuardarDatos.Name = "buttonGuardarDatos";
            this.buttonGuardarDatos.Size = new System.Drawing.Size(218, 37);
            this.buttonGuardarDatos.TabIndex = 6;
            this.buttonGuardarDatos.Text = "Guardar";
            this.buttonGuardarDatos.UseVisualStyleBackColor = true;
            this.buttonGuardarDatos.Click += new System.EventHandler(this.buttonGuardarDatos_Click);
            // 
            // buttonGuardarPropietario
            // 
            this.buttonGuardarPropietario.Location = new System.Drawing.Point(279, 292);
            this.buttonGuardarPropietario.Name = "buttonGuardarPropietario";
            this.buttonGuardarPropietario.Size = new System.Drawing.Size(176, 54);
            this.buttonGuardarPropietario.TabIndex = 6;
            this.buttonGuardarPropietario.Text = "Guardar";
            this.buttonGuardarPropietario.UseVisualStyleBackColor = true;
            this.buttonGuardarPropietario.Click += new System.EventHandler(this.buttonGuardarPropietario_Click);
            // 
            // numericUpDownCuotaMantenimiento
            // 
            this.numericUpDownCuotaMantenimiento.Location = new System.Drawing.Point(267, 235);
            this.numericUpDownCuotaMantenimiento.Name = "numericUpDownCuotaMantenimiento";
            this.numericUpDownCuotaMantenimiento.Size = new System.Drawing.Size(214, 22);
            this.numericUpDownCuotaMantenimiento.TabIndex = 7;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.tabPageReporte.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownCuotaMantenimiento)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TextBox textBoxApellido;
        private System.Windows.Forms.TextBox textBoxNombre;
        private System.Windows.Forms.TextBox textBoxDpi;
        private System.Windows.Forms.Label labelDpi;
        private System.Windows.Forms.Label labelNombre;
        private System.Windows.Forms.Label labelApellido;
        private System.Windows.Forms.TextBox textBoxNumeroCasa;
        private System.Windows.Forms.Label labelDpiDueno;
        private System.Windows.Forms.Label labelNumeroCasa;
        private System.Windows.Forms.TextBox textBoxDpiDueno;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabPage tabPageReporte;
        private System.Windows.Forms.Button buttonReporte;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button buttonGuardarDatos;
        private System.Windows.Forms.Button buttonGuardarPropietario;
        private System.Windows.Forms.NumericUpDown numericUpDownCuotaMantenimiento;
    }
}

