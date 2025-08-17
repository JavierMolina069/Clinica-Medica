namespace ClinicaMedica
{
    partial class MainForm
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtEdad = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbEspecialidad = new System.Windows.Forms.ComboBox();
            this.txtSintomas = new System.Windows.Forms.TextBox();
            this.txtTratamiento = new System.Windows.Forms.TextBox();
            this.txtDoctor = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnRegistrarFicha = new System.Windows.Forms.Button();
            this.btnGuardarHistorial = new System.Windows.Forms.Button();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.btnBuscarPaciente = new System.Windows.Forms.Button();
            this.lblContadorFichas = new System.Windows.Forms.Label();
            this.dgvHistorial = new System.Windows.Forms.DataGridView();
            this.printDocumentFicha = new System.Drawing.Printing.PrintDocument();
            this.timerFicha = new System.Windows.Forms.Timer(this.components);
            this.printPreviewDialogFichaa = new System.Windows.Forms.PrintPreviewDialog();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.btnGuardarFichas = new System.Windows.Forms.Button();
            this.btnVerFichasHistorial = new System.Windows.Forms.Button();
            this.btnReiniciarSistema = new System.Windows.Forms.Button();
            this.btnCerrarSistema = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistorial)).BeginInit();
            this.SuspendLayout();
            // 
            // txtNombre
            // 
            this.txtNombre.Font = new System.Drawing.Font("Impact", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNombre.Location = new System.Drawing.Point(572, 110);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(167, 23);
            this.txtNombre.TabIndex = 0;
            // 
            // txtEdad
            // 
            this.txtEdad.Font = new System.Drawing.Font("Impact", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEdad.Location = new System.Drawing.Point(572, 155);
            this.txtEdad.Name = "txtEdad";
            this.txtEdad.Size = new System.Drawing.Size(167, 23);
            this.txtEdad.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Impact", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(440, 113);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(125, 17);
            this.label1.TabIndex = 2;
            this.label1.Text = "Nombre del paciente:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Impact", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(458, 158);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(108, 17);
            this.label2.TabIndex = 3;
            this.label2.Text = "Edad del paciente:";
            // 
            // cmbEspecialidad
            // 
            this.cmbEspecialidad.Font = new System.Drawing.Font("Impact", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbEspecialidad.FormattingEnabled = true;
            this.cmbEspecialidad.Location = new System.Drawing.Point(611, 36);
            this.cmbEspecialidad.Name = "cmbEspecialidad";
            this.cmbEspecialidad.Size = new System.Drawing.Size(128, 25);
            this.cmbEspecialidad.TabIndex = 4;
            this.cmbEspecialidad.SelectedIndexChanged += new System.EventHandler(this.cmbEspecialidad_SelectedIndexChanged);
            // 
            // txtSintomas
            // 
            this.txtSintomas.Font = new System.Drawing.Font("Impact", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSintomas.Location = new System.Drawing.Point(572, 201);
            this.txtSintomas.Name = "txtSintomas";
            this.txtSintomas.Size = new System.Drawing.Size(167, 23);
            this.txtSintomas.TabIndex = 5;
            // 
            // txtTratamiento
            // 
            this.txtTratamiento.Font = new System.Drawing.Font("Impact", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTratamiento.Location = new System.Drawing.Point(572, 245);
            this.txtTratamiento.Name = "txtTratamiento";
            this.txtTratamiento.Size = new System.Drawing.Size(167, 23);
            this.txtTratamiento.TabIndex = 6;
            // 
            // txtDoctor
            // 
            this.txtDoctor.Font = new System.Drawing.Font("Impact", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDoctor.Location = new System.Drawing.Point(572, 285);
            this.txtDoctor.Name = "txtDoctor";
            this.txtDoctor.Size = new System.Drawing.Size(167, 23);
            this.txtDoctor.TabIndex = 7;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Impact", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(435, 204);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(134, 17);
            this.label3.TabIndex = 8;
            this.label3.Text = "Síntomas del paciente:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Impact", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(415, 248);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(150, 17);
            this.label4.TabIndex = 9;
            this.label4.Text = "Tratamiento del paciente:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Impact", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(437, 288);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(128, 17);
            this.label5.TabIndex = 10;
            this.label5.Text = "Doctor que lo atendió:";
            // 
            // btnRegistrarFicha
            // 
            this.btnRegistrarFicha.Font = new System.Drawing.Font("Impact", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegistrarFicha.Location = new System.Drawing.Point(438, 326);
            this.btnRegistrarFicha.Name = "btnRegistrarFicha";
            this.btnRegistrarFicha.Size = new System.Drawing.Size(109, 35);
            this.btnRegistrarFicha.TabIndex = 11;
            this.btnRegistrarFicha.Text = "Registrar Ficha";
            this.btnRegistrarFicha.UseVisualStyleBackColor = true;
            this.btnRegistrarFicha.Click += new System.EventHandler(this.btnRegistrarFicha_Click_1);
            // 
            // btnGuardarHistorial
            // 
            this.btnGuardarHistorial.Font = new System.Drawing.Font("Impact", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardarHistorial.Location = new System.Drawing.Point(553, 325);
            this.btnGuardarHistorial.Name = "btnGuardarHistorial";
            this.btnGuardarHistorial.Size = new System.Drawing.Size(114, 34);
            this.btnGuardarHistorial.TabIndex = 12;
            this.btnGuardarHistorial.Text = "Guardar Historial";
            this.btnGuardarHistorial.UseVisualStyleBackColor = true;
            this.btnGuardarHistorial.Click += new System.EventHandler(this.btnGuardarHistorial_Click_1);
            // 
            // txtBuscar
            // 
            this.txtBuscar.Location = new System.Drawing.Point(67, 44);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(140, 20);
            this.txtBuscar.TabIndex = 13;
            // 
            // btnBuscarPaciente
            // 
            this.btnBuscarPaciente.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnBuscarPaciente.BackgroundImage")));
            this.btnBuscarPaciente.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnBuscarPaciente.Location = new System.Drawing.Point(213, 36);
            this.btnBuscarPaciente.Name = "btnBuscarPaciente";
            this.btnBuscarPaciente.Size = new System.Drawing.Size(42, 34);
            this.btnBuscarPaciente.TabIndex = 14;
            this.btnBuscarPaciente.UseVisualStyleBackColor = true;
            this.btnBuscarPaciente.Click += new System.EventHandler(this.btnBuscarPaciente_Click_1);
            // 
            // lblContadorFichas
            // 
            this.lblContadorFichas.AutoSize = true;
            this.lblContadorFichas.Font = new System.Drawing.Font("Impact", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblContadorFichas.Location = new System.Drawing.Point(12, 9);
            this.lblContadorFichas.Name = "lblContadorFichas";
            this.lblContadorFichas.Size = new System.Drawing.Size(195, 17);
            this.lblContadorFichas.TabIndex = 15;
            this.lblContadorFichas.Text = "Número de fichas registradas hoy:";
            // 
            // dgvHistorial
            // 
            this.dgvHistorial.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHistorial.Location = new System.Drawing.Point(15, 74);
            this.dgvHistorial.Name = "dgvHistorial";
            this.dgvHistorial.Size = new System.Drawing.Size(331, 191);
            this.dgvHistorial.TabIndex = 16;
            // 
            // printDocumentFicha
            // 
            this.printDocumentFicha.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocumentFicha_PrintPage_1);
            // 
            // printPreviewDialogFichaa
            // 
            this.printPreviewDialogFichaa.AutoScrollMargin = new System.Drawing.Size(0, 0);
            this.printPreviewDialogFichaa.AutoScrollMinSize = new System.Drawing.Size(0, 0);
            this.printPreviewDialogFichaa.ClientSize = new System.Drawing.Size(400, 300);
            this.printPreviewDialogFichaa.Enabled = true;
            this.printPreviewDialogFichaa.Icon = ((System.Drawing.Icon)(resources.GetObject("printPreviewDialogFichaa.Icon")));
            this.printPreviewDialogFichaa.Name = "printPreviewDialog1";
            this.printPreviewDialogFichaa.Visible = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Impact", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(593, 13);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(171, 17);
            this.label6.TabIndex = 17;
            this.label6.Text = "Seleccione una especialidad:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Impact", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(12, 44);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(49, 17);
            this.label7.TabIndex = 18;
            this.label7.Text = "Buscar:";
            // 
            // btnGuardarFichas
            // 
            this.btnGuardarFichas.Font = new System.Drawing.Font("Impact", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardarFichas.Location = new System.Drawing.Point(438, 372);
            this.btnGuardarFichas.Name = "btnGuardarFichas";
            this.btnGuardarFichas.Size = new System.Drawing.Size(109, 35);
            this.btnGuardarFichas.TabIndex = 19;
            this.btnGuardarFichas.Text = "Guardar Fichas";
            this.btnGuardarFichas.UseVisualStyleBackColor = true;
            this.btnGuardarFichas.Click += new System.EventHandler(this.btnGuardarFichas_Click);
            // 
            // btnVerFichasHistorial
            // 
            this.btnVerFichasHistorial.Font = new System.Drawing.Font("Impact", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVerFichasHistorial.Location = new System.Drawing.Point(553, 367);
            this.btnVerFichasHistorial.Name = "btnVerFichasHistorial";
            this.btnVerFichasHistorial.Size = new System.Drawing.Size(114, 45);
            this.btnVerFichasHistorial.TabIndex = 20;
            this.btnVerFichasHistorial.Text = "Ver Fichas o Historial";
            this.btnVerFichasHistorial.UseVisualStyleBackColor = true;
            this.btnVerFichasHistorial.Click += new System.EventHandler(this.btnVerFichasHistorial_Click);
            // 
            // btnReiniciarSistema
            // 
            this.btnReiniciarSistema.Font = new System.Drawing.Font("Impact", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReiniciarSistema.Location = new System.Drawing.Point(673, 324);
            this.btnReiniciarSistema.Name = "btnReiniciarSistema";
            this.btnReiniciarSistema.Size = new System.Drawing.Size(115, 35);
            this.btnReiniciarSistema.TabIndex = 21;
            this.btnReiniciarSistema.Text = "Reiniciar Sistema";
            this.btnReiniciarSistema.UseVisualStyleBackColor = true;
            this.btnReiniciarSistema.Click += new System.EventHandler(this.btnReiniciarSistema_Click_1);
            // 
            // btnCerrarSistema
            // 
            this.btnCerrarSistema.Font = new System.Drawing.Font("Impact", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCerrarSistema.Location = new System.Drawing.Point(673, 372);
            this.btnCerrarSistema.Name = "btnCerrarSistema";
            this.btnCerrarSistema.Size = new System.Drawing.Size(115, 35);
            this.btnCerrarSistema.TabIndex = 22;
            this.btnCerrarSistema.Text = "Cerrar Sistema";
            this.btnCerrarSistema.UseVisualStyleBackColor = true;
            this.btnCerrarSistema.Click += new System.EventHandler(this.btnCerrarSistema_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnCerrarSistema);
            this.Controls.Add(this.btnReiniciarSistema);
            this.Controls.Add(this.btnVerFichasHistorial);
            this.Controls.Add(this.btnGuardarFichas);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.dgvHistorial);
            this.Controls.Add(this.lblContadorFichas);
            this.Controls.Add(this.btnBuscarPaciente);
            this.Controls.Add(this.txtBuscar);
            this.Controls.Add(this.btnGuardarHistorial);
            this.Controls.Add(this.btnRegistrarFicha);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtDoctor);
            this.Controls.Add(this.txtTratamiento);
            this.Controls.Add(this.txtSintomas);
            this.Controls.Add(this.cmbEspecialidad);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtEdad);
            this.Controls.Add(this.txtNombre);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MainForm";
            this.Text = "Pantalla Principal - Torre médica Vía Park";
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistorial)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtEdad;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbEspecialidad;
        private System.Windows.Forms.TextBox txtSintomas;
        private System.Windows.Forms.TextBox txtTratamiento;
        private System.Windows.Forms.TextBox txtDoctor;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnRegistrarFicha;
        private System.Windows.Forms.Button btnGuardarHistorial;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Button btnBuscarPaciente;
        private System.Windows.Forms.Label lblContadorFichas;
        private System.Windows.Forms.DataGridView dgvHistorial;
        private System.Drawing.Printing.PrintDocument printDocumentFicha;
        private System.Windows.Forms.Timer timerFicha;
        private System.Windows.Forms.PrintPreviewDialog printPreviewDialogFichaa;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnGuardarFichas;
        private System.Windows.Forms.Button btnVerFichasHistorial;
        private System.Windows.Forms.Button btnReiniciarSistema;
        private System.Windows.Forms.Button btnCerrarSistema;
    }
}