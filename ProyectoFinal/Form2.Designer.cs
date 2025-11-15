using System.Windows.Forms;

namespace ProyectoFinal
{
    partial class Form2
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
            this.tabCitas = new System.Windows.Forms.TabPage();
            this.cbbEstadoCitaP = new MaterialSkin.Controls.MaterialComboBox();
            this.materialLabel12 = new MaterialSkin.Controls.MaterialLabel();
            this.cbbEspecialidad = new MaterialSkin.Controls.MaterialComboBox();
            this.materialLabel10 = new MaterialSkin.Controls.MaterialLabel();
            this.btnEliminarCita = new MaterialSkin.Controls.MaterialButton();
            this.btnCrearCita = new MaterialSkin.Controls.MaterialButton();
            this.btnBuscarPaciente = new MaterialSkin.Controls.MaterialButton();
            this.cbbCodigoPacienteC = new MaterialSkin.Controls.MaterialComboBox();
            this.lblNombrePacienteC = new MaterialSkin.Controls.MaterialLabel();
            this.lblCodigoCita = new MaterialSkin.Controls.MaterialLabel();
            this.dgvCitas = new System.Windows.Forms.DataGridView();
            this.cbbMedico = new MaterialSkin.Controls.MaterialComboBox();
            this.materialLabel28 = new MaterialSkin.Controls.MaterialLabel();
            this.dtpCita = new System.Windows.Forms.DateTimePicker();
            this.materialLabel33 = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel34 = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel35 = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel36 = new MaterialSkin.Controls.MaterialLabel();
            this.tabUsuarios = new System.Windows.Forms.TabPage();
            this.materialTabControl1 = new MaterialSkin.Controls.MaterialTabControl();
            this.tabPacientes = new System.Windows.Forms.TabPage();
            this.btnLimpiarCamposPacientes = new MaterialSkin.Controls.MaterialButton();
            this.btnEliminar = new MaterialSkin.Controls.MaterialButton();
            this.btnActualizar = new MaterialSkin.Controls.MaterialButton();
            this.btnAgregar = new MaterialSkin.Controls.MaterialButton();
            this.lblCodigoActual = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel11 = new MaterialSkin.Controls.MaterialLabel();
            this.txtIdPaciente = new MaterialSkin.Controls.MaterialLabel();
            this.dgvPacientes = new System.Windows.Forms.DataGridView();
            this.cbbTipoS = new MaterialSkin.Controls.MaterialComboBox();
            this.cbbEstadoP = new MaterialSkin.Controls.MaterialComboBox();
            this.cbbGenero = new MaterialSkin.Controls.MaterialComboBox();
            this.txtDireccion = new MaterialSkin.Controls.MaterialTextBox();
            this.txtTelefono = new MaterialSkin.Controls.MaterialTextBox();
            this.materialLabel9 = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel8 = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel7 = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel6 = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel5 = new MaterialSkin.Controls.MaterialLabel();
            this.dtpFechaN = new System.Windows.Forms.DateTimePicker();
            this.materialLabel4 = new MaterialSkin.Controls.MaterialLabel();
            this.txtDpi = new MaterialSkin.Controls.MaterialTextBox();
            this.materialLabel3 = new MaterialSkin.Controls.MaterialLabel();
            this.txtNombrePaciente = new MaterialSkin.Controls.MaterialTextBox();
            this.materialLabel2 = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel1 = new MaterialSkin.Controls.MaterialLabel();
            this.tabConsultas = new System.Windows.Forms.TabPage();
            this.lblNombreMedicoConsulta = new MaterialSkin.Controls.MaterialLabel();
            this.txtObservaciones = new MaterialSkin.Controls.MaterialTextBox();
            this.materialLabel29 = new MaterialSkin.Controls.MaterialLabel();
            this.txtTratamiento = new MaterialSkin.Controls.MaterialTextBox();
            this.txtDiagnostico = new MaterialSkin.Controls.MaterialTextBox();
            this.materialLabel42 = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel19 = new MaterialSkin.Controls.MaterialLabel();
            this.materialButton1 = new MaterialSkin.Controls.MaterialButton();
            this.materialButton2 = new MaterialSkin.Controls.MaterialButton();
            this.materialButton3 = new MaterialSkin.Controls.MaterialButton();
            this.cbbCitasConsulta = new MaterialSkin.Controls.MaterialComboBox();
            this.lblNombrePacienteConsulta = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel26 = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel27 = new MaterialSkin.Controls.MaterialLabel();
            this.dgvConsultas = new System.Windows.Forms.DataGridView();
            this.materialLabel31 = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel32 = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel37 = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel38 = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel41 = new MaterialSkin.Controls.MaterialLabel();
            this.tabPagos = new System.Windows.Forms.TabPage();
            this.cbbIdConsultaPago = new MaterialSkin.Controls.MaterialComboBox();
            this.nuMontoPago = new System.Windows.Forms.NumericUpDown();
            this.materialLabel39 = new MaterialSkin.Controls.MaterialLabel();
            this.lblCodigoPacientePago = new MaterialSkin.Controls.MaterialLabel();
            this.dgvPagos = new System.Windows.Forms.DataGridView();
            this.cbbTipoPago = new MaterialSkin.Controls.MaterialComboBox();
            this.materialLabel16 = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel20 = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel22 = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel23 = new MaterialSkin.Controls.MaterialLabel();
            this.materialLabel24 = new MaterialSkin.Controls.MaterialLabel();
            this.materialTabSelector1 = new MaterialSkin.Controls.MaterialTabSelector();
            this.btnCrearPago = new MaterialSkin.Controls.MaterialButton();
            this.btnBuscarConsultaCtia = new MaterialSkin.Controls.MaterialButton();
            this.tabCitas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCitas)).BeginInit();
            this.materialTabControl1.SuspendLayout();
            this.tabPacientes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPacientes)).BeginInit();
            this.tabConsultas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConsultas)).BeginInit();
            this.tabPagos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nuMontoPago)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPagos)).BeginInit();
            this.SuspendLayout();
            // 
            // tabCitas
            // 
            this.tabCitas.Controls.Add(this.cbbEstadoCitaP);
            this.tabCitas.Controls.Add(this.materialLabel12);
            this.tabCitas.Controls.Add(this.cbbEspecialidad);
            this.tabCitas.Controls.Add(this.materialLabel10);
            this.tabCitas.Controls.Add(this.btnEliminarCita);
            this.tabCitas.Controls.Add(this.btnCrearCita);
            this.tabCitas.Controls.Add(this.btnBuscarPaciente);
            this.tabCitas.Controls.Add(this.cbbCodigoPacienteC);
            this.tabCitas.Controls.Add(this.lblNombrePacienteC);
            this.tabCitas.Controls.Add(this.lblCodigoCita);
            this.tabCitas.Controls.Add(this.dgvCitas);
            this.tabCitas.Controls.Add(this.cbbMedico);
            this.tabCitas.Controls.Add(this.materialLabel28);
            this.tabCitas.Controls.Add(this.dtpCita);
            this.tabCitas.Controls.Add(this.materialLabel33);
            this.tabCitas.Controls.Add(this.materialLabel34);
            this.tabCitas.Controls.Add(this.materialLabel35);
            this.tabCitas.Controls.Add(this.materialLabel36);
            this.tabCitas.Location = new System.Drawing.Point(4, 22);
            this.tabCitas.Name = "tabCitas";
            this.tabCitas.Padding = new System.Windows.Forms.Padding(3);
            this.tabCitas.Size = new System.Drawing.Size(1157, 705);
            this.tabCitas.TabIndex = 1;
            this.tabCitas.Text = "Citas";
            this.tabCitas.UseVisualStyleBackColor = true;
            this.tabCitas.Click += new System.EventHandler(this.tabCitas_Click);
            this.tabCitas.Enter += new System.EventHandler(this.tabCitas_Enter_1);
            // 
            // cbbEstadoCitaP
            // 
            this.cbbEstadoCitaP.AutoResize = false;
            this.cbbEstadoCitaP.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cbbEstadoCitaP.Depth = 0;
            this.cbbEstadoCitaP.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.cbbEstadoCitaP.DropDownHeight = 118;
            this.cbbEstadoCitaP.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbEstadoCitaP.DropDownWidth = 121;
            this.cbbEstadoCitaP.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.cbbEstadoCitaP.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cbbEstadoCitaP.FormattingEnabled = true;
            this.cbbEstadoCitaP.IntegralHeight = false;
            this.cbbEstadoCitaP.ItemHeight = 29;
            this.cbbEstadoCitaP.Items.AddRange(new object[] {
            "Programada",
            "Atendida",
            "Cancelada",
            "No asistió"});
            this.cbbEstadoCitaP.Location = new System.Drawing.Point(751, 215);
            this.cbbEstadoCitaP.MaxDropDownItems = 4;
            this.cbbEstadoCitaP.MouseState = MaterialSkin.MouseState.OUT;
            this.cbbEstadoCitaP.Name = "cbbEstadoCitaP";
            this.cbbEstadoCitaP.Size = new System.Drawing.Size(345, 35);
            this.cbbEstadoCitaP.StartIndex = 0;
            this.cbbEstadoCitaP.TabIndex = 55;
            this.cbbEstadoCitaP.UseTallSize = false;
            // 
            // materialLabel12
            // 
            this.materialLabel12.AutoSize = true;
            this.materialLabel12.Depth = 0;
            this.materialLabel12.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel12.ForeColor = System.Drawing.Color.Transparent;
            this.materialLabel12.Location = new System.Drawing.Point(611, 231);
            this.materialLabel12.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel12.Name = "materialLabel12";
            this.materialLabel12.Size = new System.Drawing.Size(118, 19);
            this.materialLabel12.TabIndex = 54;
            this.materialLabel12.Text = "Estado de la cita";
            this.materialLabel12.Click += new System.EventHandler(this.materialLabel12_Click);
            // 
            // cbbEspecialidad
            // 
            this.cbbEspecialidad.AutoResize = false;
            this.cbbEspecialidad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cbbEspecialidad.Depth = 0;
            this.cbbEspecialidad.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.cbbEspecialidad.DropDownHeight = 118;
            this.cbbEspecialidad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbEspecialidad.DropDownWidth = 121;
            this.cbbEspecialidad.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.cbbEspecialidad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cbbEspecialidad.FormattingEnabled = true;
            this.cbbEspecialidad.IntegralHeight = false;
            this.cbbEspecialidad.ItemHeight = 29;
            this.cbbEspecialidad.Items.AddRange(new object[] {
            "Medicina General",
            "Pediatría",
            "Ginecología",
            "Medicina Interna"});
            this.cbbEspecialidad.Location = new System.Drawing.Point(751, 118);
            this.cbbEspecialidad.MaxDropDownItems = 4;
            this.cbbEspecialidad.MouseState = MaterialSkin.MouseState.OUT;
            this.cbbEspecialidad.Name = "cbbEspecialidad";
            this.cbbEspecialidad.Size = new System.Drawing.Size(345, 35);
            this.cbbEspecialidad.StartIndex = 0;
            this.cbbEspecialidad.TabIndex = 53;
            this.cbbEspecialidad.UseTallSize = false;
            // 
            // materialLabel10
            // 
            this.materialLabel10.AutoSize = true;
            this.materialLabel10.Depth = 0;
            this.materialLabel10.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel10.ForeColor = System.Drawing.Color.Transparent;
            this.materialLabel10.Location = new System.Drawing.Point(638, 134);
            this.materialLabel10.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel10.Name = "materialLabel10";
            this.materialLabel10.Size = new System.Drawing.Size(91, 19);
            this.materialLabel10.TabIndex = 52;
            this.materialLabel10.Text = "Especialidad";
            // 
            // btnEliminarCita
            // 
            this.btnEliminarCita.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnEliminarCita.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnEliminarCita.Depth = 0;
            this.btnEliminarCita.HighEmphasis = true;
            this.btnEliminarCita.Icon = null;
            this.btnEliminarCita.Location = new System.Drawing.Point(221, 221);
            this.btnEliminarCita.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnEliminarCita.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnEliminarCita.Name = "btnEliminarCita";
            this.btnEliminarCita.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnEliminarCita.Size = new System.Drawing.Size(88, 36);
            this.btnEliminarCita.TabIndex = 50;
            this.btnEliminarCita.Text = "Eliminar";
            this.btnEliminarCita.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnEliminarCita.UseAccentColor = false;
            this.btnEliminarCita.UseVisualStyleBackColor = true;
            // 
            // btnCrearCita
            // 
            this.btnCrearCita.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnCrearCita.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnCrearCita.Depth = 0;
            this.btnCrearCita.HighEmphasis = true;
            this.btnCrearCita.Icon = null;
            this.btnCrearCita.Location = new System.Drawing.Point(146, 221);
            this.btnCrearCita.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnCrearCita.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnCrearCita.Name = "btnCrearCita";
            this.btnCrearCita.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnCrearCita.Size = new System.Drawing.Size(67, 36);
            this.btnCrearCita.TabIndex = 49;
            this.btnCrearCita.Text = "Crear";
            this.btnCrearCita.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnCrearCita.UseAccentColor = false;
            this.btnCrearCita.UseVisualStyleBackColor = true;
            this.btnCrearCita.Click += new System.EventHandler(this.btnCrearCita_Click);
            // 
            // btnBuscarPaciente
            // 
            this.btnBuscarPaciente.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnBuscarPaciente.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnBuscarPaciente.Depth = 0;
            this.btnBuscarPaciente.HighEmphasis = true;
            this.btnBuscarPaciente.Icon = null;
            this.btnBuscarPaciente.Location = new System.Drawing.Point(61, 221);
            this.btnBuscarPaciente.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnBuscarPaciente.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnBuscarPaciente.Name = "btnBuscarPaciente";
            this.btnBuscarPaciente.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnBuscarPaciente.Size = new System.Drawing.Size(77, 36);
            this.btnBuscarPaciente.TabIndex = 48;
            this.btnBuscarPaciente.Text = "Buscar";
            this.btnBuscarPaciente.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnBuscarPaciente.UseAccentColor = false;
            this.btnBuscarPaciente.UseVisualStyleBackColor = true;
            this.btnBuscarPaciente.Click += new System.EventHandler(this.btnBuscarPaciente_Click);
            // 
            // cbbCodigoPacienteC
            // 
            this.cbbCodigoPacienteC.AutoResize = false;
            this.cbbCodigoPacienteC.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cbbCodigoPacienteC.Depth = 0;
            this.cbbCodigoPacienteC.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.cbbCodigoPacienteC.DropDownHeight = 118;
            this.cbbCodigoPacienteC.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbCodigoPacienteC.DropDownWidth = 121;
            this.cbbCodigoPacienteC.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.cbbCodigoPacienteC.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cbbCodigoPacienteC.FormattingEnabled = true;
            this.cbbCodigoPacienteC.IntegralHeight = false;
            this.cbbCodigoPacienteC.ItemHeight = 29;
            this.cbbCodigoPacienteC.Location = new System.Drawing.Point(189, 51);
            this.cbbCodigoPacienteC.MaxDropDownItems = 4;
            this.cbbCodigoPacienteC.MouseState = MaterialSkin.MouseState.OUT;
            this.cbbCodigoPacienteC.Name = "cbbCodigoPacienteC";
            this.cbbCodigoPacienteC.Size = new System.Drawing.Size(345, 35);
            this.cbbCodigoPacienteC.StartIndex = 0;
            this.cbbCodigoPacienteC.TabIndex = 47;
            this.cbbCodigoPacienteC.UseTallSize = false;
            // 
            // lblNombrePacienteC
            // 
            this.lblNombrePacienteC.AutoSize = true;
            this.lblNombrePacienteC.Depth = 0;
            this.lblNombrePacienteC.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblNombrePacienteC.Location = new System.Drawing.Point(190, 99);
            this.lblNombrePacienteC.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblNombrePacienteC.Name = "lblNombrePacienteC";
            this.lblNombrePacienteC.Size = new System.Drawing.Size(57, 19);
            this.lblNombrePacienteC.TabIndex = 46;
            this.lblNombrePacienteC.Text = "Nombre";
            // 
            // lblCodigoCita
            // 
            this.lblCodigoCita.AutoSize = true;
            this.lblCodigoCita.Depth = 0;
            this.lblCodigoCita.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCodigoCita.Location = new System.Drawing.Point(190, 14);
            this.lblCodigoCita.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblCodigoCita.Name = "lblCodigoCita";
            this.lblCodigoCita.Size = new System.Drawing.Size(55, 19);
            this.lblCodigoCita.TabIndex = 39;
            this.lblCodigoCita.Text = "Código ";
            // 
            // dgvCitas
            // 
            this.dgvCitas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCitas.Location = new System.Drawing.Point(0, 266);
            this.dgvCitas.Name = "dgvCitas";
            this.dgvCitas.Size = new System.Drawing.Size(1148, 493);
            this.dgvCitas.TabIndex = 38;
            this.dgvCitas.SelectionChanged += new System.EventHandler(this.dgvCitas_SelectionChanged);
            // 
            // cbbMedico
            // 
            this.cbbMedico.AutoResize = false;
            this.cbbMedico.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cbbMedico.Depth = 0;
            this.cbbMedico.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.cbbMedico.DropDownHeight = 118;
            this.cbbMedico.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbMedico.DropDownWidth = 121;
            this.cbbMedico.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.cbbMedico.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cbbMedico.FormattingEnabled = true;
            this.cbbMedico.IntegralHeight = false;
            this.cbbMedico.ItemHeight = 29;
            this.cbbMedico.Items.AddRange(new object[] {
            "Dra. Ilse Az",
            "Dr. Diego Lopez",
            "Dra. Maria Perez",
            "Dr. Juan Sanchez"});
            this.cbbMedico.Location = new System.Drawing.Point(751, 168);
            this.cbbMedico.MaxDropDownItems = 4;
            this.cbbMedico.MouseState = MaterialSkin.MouseState.OUT;
            this.cbbMedico.Name = "cbbMedico";
            this.cbbMedico.Size = new System.Drawing.Size(345, 35);
            this.cbbMedico.StartIndex = 0;
            this.cbbMedico.TabIndex = 36;
            this.cbbMedico.UseTallSize = false;
            // 
            // materialLabel28
            // 
            this.materialLabel28.AutoSize = true;
            this.materialLabel28.Depth = 0;
            this.materialLabel28.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel28.ForeColor = System.Drawing.Color.Transparent;
            this.materialLabel28.Location = new System.Drawing.Point(582, 184);
            this.materialLabel28.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel28.Name = "materialLabel28";
            this.materialLabel28.Size = new System.Drawing.Size(147, 19);
            this.materialLabel28.TabIndex = 32;
            this.materialLabel28.Text = "Médico responsable:";
            // 
            // dtpCita
            // 
            this.dtpCita.Location = new System.Drawing.Point(191, 155);
            this.dtpCita.Name = "dtpCita";
            this.dtpCita.Size = new System.Drawing.Size(345, 20);
            this.dtpCita.TabIndex = 27;
            // 
            // materialLabel33
            // 
            this.materialLabel33.AutoSize = true;
            this.materialLabel33.Depth = 0;
            this.materialLabel33.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel33.ForeColor = System.Drawing.Color.Transparent;
            this.materialLabel33.Location = new System.Drawing.Point(83, 155);
            this.materialLabel33.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel33.Name = "materialLabel33";
            this.materialLabel33.Size = new System.Drawing.Size(99, 19);
            this.materialLabel33.TabIndex = 26;
            this.materialLabel33.Text = "Fecha de cita:";
            // 
            // materialLabel34
            // 
            this.materialLabel34.AutoSize = true;
            this.materialLabel34.Depth = 0;
            this.materialLabel34.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel34.ForeColor = System.Drawing.Color.Transparent;
            this.materialLabel34.Location = new System.Drawing.Point(58, 99);
            this.materialLabel34.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel34.Name = "materialLabel34";
            this.materialLabel34.Size = new System.Drawing.Size(125, 19);
            this.materialLabel34.TabIndex = 24;
            this.materialLabel34.Text = "Nombre paciente:";
            // 
            // materialLabel35
            // 
            this.materialLabel35.AutoSize = true;
            this.materialLabel35.Depth = 0;
            this.materialLabel35.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel35.Location = new System.Drawing.Point(76, 14);
            this.materialLabel35.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel35.Name = "materialLabel35";
            this.materialLabel35.Size = new System.Drawing.Size(106, 19);
            this.materialLabel35.TabIndex = 22;
            this.materialLabel35.Text = "Código de cita:";
            // 
            // materialLabel36
            // 
            this.materialLabel36.AutoSize = true;
            this.materialLabel36.Depth = 0;
            this.materialLabel36.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel36.ForeColor = System.Drawing.Color.Transparent;
            this.materialLabel36.Location = new System.Drawing.Point(39, 51);
            this.materialLabel36.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel36.Name = "materialLabel36";
            this.materialLabel36.Size = new System.Drawing.Size(144, 19);
            this.materialLabel36.TabIndex = 21;
            this.materialLabel36.Text = "Código del paciente:";
            // 
            // tabUsuarios
            // 
            this.tabUsuarios.Location = new System.Drawing.Point(4, 22);
            this.tabUsuarios.Name = "tabUsuarios";
            this.tabUsuarios.Size = new System.Drawing.Size(1157, 705);
            this.tabUsuarios.TabIndex = 5;
            this.tabUsuarios.Text = "Gestión de usuarios";
            this.tabUsuarios.UseVisualStyleBackColor = true;
            // 
            // materialTabControl1
            // 
            this.materialTabControl1.Controls.Add(this.tabPacientes);
            this.materialTabControl1.Controls.Add(this.tabCitas);
            this.materialTabControl1.Controls.Add(this.tabConsultas);
            this.materialTabControl1.Controls.Add(this.tabPagos);
            this.materialTabControl1.Controls.Add(this.tabUsuarios);
            this.materialTabControl1.Depth = 0;
            this.materialTabControl1.Font = new System.Drawing.Font("Rockwell", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.materialTabControl1.Location = new System.Drawing.Point(1, 87);
            this.materialTabControl1.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialTabControl1.Multiline = true;
            this.materialTabControl1.Name = "materialTabControl1";
            this.materialTabControl1.SelectedIndex = 0;
            this.materialTabControl1.Size = new System.Drawing.Size(1165, 731);
            this.materialTabControl1.TabIndex = 0;
            this.materialTabControl1.Enter += new System.EventHandler(this.materialTabControl1_Enter);
            // 
            // tabPacientes
            // 
            this.tabPacientes.BackColor = System.Drawing.Color.White;
            this.tabPacientes.Controls.Add(this.btnLimpiarCamposPacientes);
            this.tabPacientes.Controls.Add(this.btnEliminar);
            this.tabPacientes.Controls.Add(this.btnActualizar);
            this.tabPacientes.Controls.Add(this.btnAgregar);
            this.tabPacientes.Controls.Add(this.lblCodigoActual);
            this.tabPacientes.Controls.Add(this.materialLabel11);
            this.tabPacientes.Controls.Add(this.txtIdPaciente);
            this.tabPacientes.Controls.Add(this.dgvPacientes);
            this.tabPacientes.Controls.Add(this.cbbTipoS);
            this.tabPacientes.Controls.Add(this.cbbEstadoP);
            this.tabPacientes.Controls.Add(this.cbbGenero);
            this.tabPacientes.Controls.Add(this.txtDireccion);
            this.tabPacientes.Controls.Add(this.txtTelefono);
            this.tabPacientes.Controls.Add(this.materialLabel9);
            this.tabPacientes.Controls.Add(this.materialLabel8);
            this.tabPacientes.Controls.Add(this.materialLabel7);
            this.tabPacientes.Controls.Add(this.materialLabel6);
            this.tabPacientes.Controls.Add(this.materialLabel5);
            this.tabPacientes.Controls.Add(this.dtpFechaN);
            this.tabPacientes.Controls.Add(this.materialLabel4);
            this.tabPacientes.Controls.Add(this.txtDpi);
            this.tabPacientes.Controls.Add(this.materialLabel3);
            this.tabPacientes.Controls.Add(this.txtNombrePaciente);
            this.tabPacientes.Controls.Add(this.materialLabel2);
            this.tabPacientes.Controls.Add(this.materialLabel1);
            this.tabPacientes.ForeColor = System.Drawing.Color.Transparent;
            this.tabPacientes.Location = new System.Drawing.Point(4, 22);
            this.tabPacientes.Name = "tabPacientes";
            this.tabPacientes.Padding = new System.Windows.Forms.Padding(3);
            this.tabPacientes.Size = new System.Drawing.Size(1157, 705);
            this.tabPacientes.TabIndex = 0;
            this.tabPacientes.Text = "Pacientes";
            this.tabPacientes.Click += new System.EventHandler(this.tabPacientes_Click);
            // 
            // btnLimpiarCamposPacientes
            // 
            this.btnLimpiarCamposPacientes.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnLimpiarCamposPacientes.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnLimpiarCamposPacientes.Depth = 0;
            this.btnLimpiarCamposPacientes.HighEmphasis = true;
            this.btnLimpiarCamposPacientes.Icon = null;
            this.btnLimpiarCamposPacientes.Location = new System.Drawing.Point(375, 247);
            this.btnLimpiarCamposPacientes.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnLimpiarCamposPacientes.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnLimpiarCamposPacientes.Name = "btnLimpiarCamposPacientes";
            this.btnLimpiarCamposPacientes.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnLimpiarCamposPacientes.Size = new System.Drawing.Size(143, 36);
            this.btnLimpiarCamposPacientes.TabIndex = 24;
            this.btnLimpiarCamposPacientes.Text = "Limpiar campos";
            this.btnLimpiarCamposPacientes.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnLimpiarCamposPacientes.UseAccentColor = false;
            this.btnLimpiarCamposPacientes.UseVisualStyleBackColor = true;
            this.btnLimpiarCamposPacientes.Click += new System.EventHandler(this.btnLimpiarCamposPacientes_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnEliminar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnEliminar.Depth = 0;
            this.btnEliminar.HighEmphasis = true;
            this.btnEliminar.Icon = null;
            this.btnEliminar.Location = new System.Drawing.Point(279, 247);
            this.btnEliminar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnEliminar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnEliminar.Size = new System.Drawing.Size(88, 36);
            this.btnEliminar.TabIndex = 23;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnEliminar.UseAccentColor = false;
            this.btnEliminar.UseVisualStyleBackColor = true;
            // 
            // btnActualizar
            // 
            this.btnActualizar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnActualizar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnActualizar.Depth = 0;
            this.btnActualizar.HighEmphasis = true;
            this.btnActualizar.Icon = null;
            this.btnActualizar.Location = new System.Drawing.Point(162, 247);
            this.btnActualizar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnActualizar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnActualizar.Size = new System.Drawing.Size(109, 36);
            this.btnActualizar.TabIndex = 22;
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnActualizar.UseAccentColor = false;
            this.btnActualizar.UseVisualStyleBackColor = true;
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            // 
            // btnAgregar
            // 
            this.btnAgregar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnAgregar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnAgregar.Depth = 0;
            this.btnAgregar.HighEmphasis = true;
            this.btnAgregar.Icon = null;
            this.btnAgregar.Location = new System.Drawing.Point(66, 247);
            this.btnAgregar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnAgregar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnAgregar.Size = new System.Drawing.Size(88, 36);
            this.btnAgregar.TabIndex = 21;
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnAgregar.UseAccentColor = false;
            this.btnAgregar.UseVisualStyleBackColor = true;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // lblCodigoActual
            // 
            this.lblCodigoActual.AutoSize = true;
            this.lblCodigoActual.Depth = 0;
            this.lblCodigoActual.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCodigoActual.Location = new System.Drawing.Point(718, 28);
            this.lblCodigoActual.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblCodigoActual.Name = "lblCodigoActual";
            this.lblCodigoActual.Size = new System.Drawing.Size(144, 19);
            this.lblCodigoActual.TabIndex = 20;
            this.lblCodigoActual.Text = "Código del paciente:";
            // 
            // materialLabel11
            // 
            this.materialLabel11.AutoSize = true;
            this.materialLabel11.Depth = 0;
            this.materialLabel11.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel11.Location = new System.Drawing.Point(568, 28);
            this.materialLabel11.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel11.Name = "materialLabel11";
            this.materialLabel11.Size = new System.Drawing.Size(144, 19);
            this.materialLabel11.TabIndex = 19;
            this.materialLabel11.Text = "Código del paciente:";
            // 
            // txtIdPaciente
            // 
            this.txtIdPaciente.AutoSize = true;
            this.txtIdPaciente.Depth = 0;
            this.txtIdPaciente.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtIdPaciente.Location = new System.Drawing.Point(194, 28);
            this.txtIdPaciente.MouseState = MaterialSkin.MouseState.HOVER;
            this.txtIdPaciente.Name = "txtIdPaciente";
            this.txtIdPaciente.Size = new System.Drawing.Size(144, 19);
            this.txtIdPaciente.TabIndex = 18;
            this.txtIdPaciente.Text = "Código del paciente:";
            // 
            // dgvPacientes
            // 
            this.dgvPacientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPacientes.Location = new System.Drawing.Point(6, 292);
            this.dgvPacientes.Name = "dgvPacientes";
            this.dgvPacientes.Size = new System.Drawing.Size(1148, 481);
            this.dgvPacientes.TabIndex = 17;
            this.dgvPacientes.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPacientes_CellContentClick);
            this.dgvPacientes.SelectionChanged += new System.EventHandler(this.dgvPacientes_SelectionChanged);
            // 
            // cbbTipoS
            // 
            this.cbbTipoS.AutoResize = false;
            this.cbbTipoS.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cbbTipoS.Depth = 0;
            this.cbbTipoS.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.cbbTipoS.DropDownHeight = 118;
            this.cbbTipoS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbTipoS.DropDownWidth = 121;
            this.cbbTipoS.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.cbbTipoS.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cbbTipoS.FormattingEnabled = true;
            this.cbbTipoS.IntegralHeight = false;
            this.cbbTipoS.ItemHeight = 29;
            this.cbbTipoS.Items.AddRange(new object[] {
            "A+",
            "A−",
            "B+",
            "B−",
            "eAB+",
            "AB−",
            "O+",
            "O−"});
            this.cbbTipoS.Location = new System.Drawing.Point(197, 203);
            this.cbbTipoS.MaxDropDownItems = 4;
            this.cbbTipoS.MouseState = MaterialSkin.MouseState.OUT;
            this.cbbTipoS.Name = "cbbTipoS";
            this.cbbTipoS.Size = new System.Drawing.Size(345, 35);
            this.cbbTipoS.StartIndex = 0;
            this.cbbTipoS.TabIndex = 16;
            this.cbbTipoS.UseTallSize = false;
            // 
            // cbbEstadoP
            // 
            this.cbbEstadoP.AutoResize = false;
            this.cbbEstadoP.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cbbEstadoP.Depth = 0;
            this.cbbEstadoP.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.cbbEstadoP.DropDownHeight = 118;
            this.cbbEstadoP.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbEstadoP.DropDownWidth = 121;
            this.cbbEstadoP.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.cbbEstadoP.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cbbEstadoP.FormattingEnabled = true;
            this.cbbEstadoP.IntegralHeight = false;
            this.cbbEstadoP.ItemHeight = 29;
            this.cbbEstadoP.Items.AddRange(new object[] {
            "Activo",
            "Inactivo",
            "Fallecido"});
            this.cbbEstadoP.Location = new System.Drawing.Point(718, 203);
            this.cbbEstadoP.MaxDropDownItems = 4;
            this.cbbEstadoP.MouseState = MaterialSkin.MouseState.OUT;
            this.cbbEstadoP.Name = "cbbEstadoP";
            this.cbbEstadoP.Size = new System.Drawing.Size(345, 35);
            this.cbbEstadoP.StartIndex = 0;
            this.cbbEstadoP.TabIndex = 15;
            this.cbbEstadoP.UseTallSize = false;
            // 
            // cbbGenero
            // 
            this.cbbGenero.AutoResize = false;
            this.cbbGenero.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cbbGenero.Depth = 0;
            this.cbbGenero.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.cbbGenero.DropDownHeight = 118;
            this.cbbGenero.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbGenero.DropDownWidth = 121;
            this.cbbGenero.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.cbbGenero.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cbbGenero.FormattingEnabled = true;
            this.cbbGenero.IntegralHeight = false;
            this.cbbGenero.ItemHeight = 29;
            this.cbbGenero.Items.AddRange(new object[] {
            "Femenino",
            "Masculino",
            "Otro"});
            this.cbbGenero.Location = new System.Drawing.Point(718, 157);
            this.cbbGenero.MaxDropDownItems = 4;
            this.cbbGenero.MouseState = MaterialSkin.MouseState.OUT;
            this.cbbGenero.Name = "cbbGenero";
            this.cbbGenero.Size = new System.Drawing.Size(345, 35);
            this.cbbGenero.StartIndex = 0;
            this.cbbGenero.TabIndex = 14;
            this.cbbGenero.UseTallSize = false;
            // 
            // txtDireccion
            // 
            this.txtDireccion.AnimateReadOnly = false;
            this.txtDireccion.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDireccion.Depth = 0;
            this.txtDireccion.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtDireccion.LeadingIcon = null;
            this.txtDireccion.Location = new System.Drawing.Point(718, 110);
            this.txtDireccion.MaxLength = 50;
            this.txtDireccion.MouseState = MaterialSkin.MouseState.OUT;
            this.txtDireccion.Multiline = false;
            this.txtDireccion.Name = "txtDireccion";
            this.txtDireccion.Size = new System.Drawing.Size(345, 36);
            this.txtDireccion.TabIndex = 13;
            this.txtDireccion.Text = "";
            this.txtDireccion.TrailingIcon = null;
            this.txtDireccion.UseTallSize = false;
            // 
            // txtTelefono
            // 
            this.txtTelefono.AnimateReadOnly = false;
            this.txtTelefono.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTelefono.Depth = 0;
            this.txtTelefono.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtTelefono.LeadingIcon = null;
            this.txtTelefono.Location = new System.Drawing.Point(718, 61);
            this.txtTelefono.MaxLength = 50;
            this.txtTelefono.MouseState = MaterialSkin.MouseState.OUT;
            this.txtTelefono.Multiline = false;
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(345, 36);
            this.txtTelefono.TabIndex = 12;
            this.txtTelefono.Text = "";
            this.txtTelefono.TrailingIcon = null;
            this.txtTelefono.UseTallSize = false;
            // 
            // materialLabel9
            // 
            this.materialLabel9.AutoSize = true;
            this.materialLabel9.Depth = 0;
            this.materialLabel9.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel9.ForeColor = System.Drawing.Color.Transparent;
            this.materialLabel9.Location = new System.Drawing.Point(569, 207);
            this.materialLabel9.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel9.Name = "materialLabel9";
            this.materialLabel9.Size = new System.Drawing.Size(143, 19);
            this.materialLabel9.TabIndex = 11;
            this.materialLabel9.Text = "Estado del paciente:";
            // 
            // materialLabel8
            // 
            this.materialLabel8.AutoSize = true;
            this.materialLabel8.Depth = 0;
            this.materialLabel8.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel8.ForeColor = System.Drawing.Color.Transparent;
            this.materialLabel8.Location = new System.Drawing.Point(72, 207);
            this.materialLabel8.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel8.Name = "materialLabel8";
            this.materialLabel8.Size = new System.Drawing.Size(110, 19);
            this.materialLabel8.TabIndex = 10;
            this.materialLabel8.Text = "Tipo de sangre:";
            // 
            // materialLabel7
            // 
            this.materialLabel7.AutoSize = true;
            this.materialLabel7.Depth = 0;
            this.materialLabel7.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel7.ForeColor = System.Drawing.Color.Transparent;
            this.materialLabel7.Location = new System.Drawing.Point(657, 173);
            this.materialLabel7.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel7.Name = "materialLabel7";
            this.materialLabel7.Size = new System.Drawing.Size(55, 19);
            this.materialLabel7.TabIndex = 9;
            this.materialLabel7.Text = "Genero:";
            // 
            // materialLabel6
            // 
            this.materialLabel6.AutoSize = true;
            this.materialLabel6.Depth = 0;
            this.materialLabel6.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel6.ForeColor = System.Drawing.Color.Transparent;
            this.materialLabel6.Location = new System.Drawing.Point(641, 113);
            this.materialLabel6.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel6.Name = "materialLabel6";
            this.materialLabel6.Size = new System.Drawing.Size(71, 19);
            this.materialLabel6.TabIndex = 8;
            this.materialLabel6.Text = "Dirección:";
            // 
            // materialLabel5
            // 
            this.materialLabel5.AutoSize = true;
            this.materialLabel5.Depth = 0;
            this.materialLabel5.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel5.ForeColor = System.Drawing.Color.Transparent;
            this.materialLabel5.Location = new System.Drawing.Point(644, 64);
            this.materialLabel5.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel5.Name = "materialLabel5";
            this.materialLabel5.Size = new System.Drawing.Size(68, 19);
            this.materialLabel5.TabIndex = 7;
            this.materialLabel5.Text = "Teléfono:";
            // 
            // dtpFechaN
            // 
            this.dtpFechaN.Location = new System.Drawing.Point(197, 169);
            this.dtpFechaN.Name = "dtpFechaN";
            this.dtpFechaN.Size = new System.Drawing.Size(345, 20);
            this.dtpFechaN.TabIndex = 6;
            // 
            // materialLabel4
            // 
            this.materialLabel4.AutoSize = true;
            this.materialLabel4.Depth = 0;
            this.materialLabel4.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel4.ForeColor = System.Drawing.Color.Transparent;
            this.materialLabel4.Location = new System.Drawing.Point(30, 173);
            this.materialLabel4.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel4.Name = "materialLabel4";
            this.materialLabel4.Size = new System.Drawing.Size(152, 19);
            this.materialLabel4.TabIndex = 5;
            this.materialLabel4.Text = "Fecha de nacimiento:";
            // 
            // txtDpi
            // 
            this.txtDpi.AnimateReadOnly = false;
            this.txtDpi.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDpi.Depth = 0;
            this.txtDpi.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtDpi.LeadingIcon = null;
            this.txtDpi.Location = new System.Drawing.Point(197, 110);
            this.txtDpi.MaxLength = 50;
            this.txtDpi.MouseState = MaterialSkin.MouseState.OUT;
            this.txtDpi.Multiline = false;
            this.txtDpi.Name = "txtDpi";
            this.txtDpi.Size = new System.Drawing.Size(345, 36);
            this.txtDpi.TabIndex = 4;
            this.txtDpi.Text = "";
            this.txtDpi.TrailingIcon = null;
            this.txtDpi.UseTallSize = false;
            // 
            // materialLabel3
            // 
            this.materialLabel3.AutoSize = true;
            this.materialLabel3.Depth = 0;
            this.materialLabel3.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel3.ForeColor = System.Drawing.Color.Transparent;
            this.materialLabel3.Location = new System.Drawing.Point(42, 113);
            this.materialLabel3.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel3.Name = "materialLabel3";
            this.materialLabel3.Size = new System.Drawing.Size(140, 19);
            this.materialLabel3.TabIndex = 3;
            this.materialLabel3.Text = "DPI/CUI/Pasaporte:";
            // 
            // txtNombrePaciente
            // 
            this.txtNombrePaciente.AnimateReadOnly = false;
            this.txtNombrePaciente.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNombrePaciente.Depth = 0;
            this.txtNombrePaciente.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtNombrePaciente.LeadingIcon = null;
            this.txtNombrePaciente.Location = new System.Drawing.Point(197, 62);
            this.txtNombrePaciente.MaxLength = 50;
            this.txtNombrePaciente.MouseState = MaterialSkin.MouseState.OUT;
            this.txtNombrePaciente.Multiline = false;
            this.txtNombrePaciente.Name = "txtNombrePaciente";
            this.txtNombrePaciente.Size = new System.Drawing.Size(345, 36);
            this.txtNombrePaciente.TabIndex = 2;
            this.txtNombrePaciente.Text = "";
            this.txtNombrePaciente.TrailingIcon = null;
            this.txtNombrePaciente.UseTallSize = false;
            // 
            // materialLabel2
            // 
            this.materialLabel2.AutoSize = true;
            this.materialLabel2.Depth = 0;
            this.materialLabel2.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel2.Location = new System.Drawing.Point(38, 28);
            this.materialLabel2.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel2.Name = "materialLabel2";
            this.materialLabel2.Size = new System.Drawing.Size(144, 19);
            this.materialLabel2.TabIndex = 1;
            this.materialLabel2.Text = "Código del paciente:";
            // 
            // materialLabel1
            // 
            this.materialLabel1.AutoSize = true;
            this.materialLabel1.Depth = 0;
            this.materialLabel1.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel1.ForeColor = System.Drawing.Color.Transparent;
            this.materialLabel1.Location = new System.Drawing.Point(51, 64);
            this.materialLabel1.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel1.Name = "materialLabel1";
            this.materialLabel1.Size = new System.Drawing.Size(131, 19);
            this.materialLabel1.TabIndex = 0;
            this.materialLabel1.Text = "Nombre completo:";
            this.materialLabel1.Click += new System.EventHandler(this.materialLabel1_Click);
            // 
            // tabConsultas
            // 
            this.tabConsultas.Controls.Add(this.lblNombreMedicoConsulta);
            this.tabConsultas.Controls.Add(this.txtObservaciones);
            this.tabConsultas.Controls.Add(this.materialLabel29);
            this.tabConsultas.Controls.Add(this.txtTratamiento);
            this.tabConsultas.Controls.Add(this.txtDiagnostico);
            this.tabConsultas.Controls.Add(this.materialLabel42);
            this.tabConsultas.Controls.Add(this.materialLabel19);
            this.tabConsultas.Controls.Add(this.materialButton1);
            this.tabConsultas.Controls.Add(this.materialButton2);
            this.tabConsultas.Controls.Add(this.materialButton3);
            this.tabConsultas.Controls.Add(this.cbbCitasConsulta);
            this.tabConsultas.Controls.Add(this.lblNombrePacienteConsulta);
            this.tabConsultas.Controls.Add(this.materialLabel26);
            this.tabConsultas.Controls.Add(this.materialLabel27);
            this.tabConsultas.Controls.Add(this.dgvConsultas);
            this.tabConsultas.Controls.Add(this.materialLabel31);
            this.tabConsultas.Controls.Add(this.materialLabel32);
            this.tabConsultas.Controls.Add(this.materialLabel37);
            this.tabConsultas.Controls.Add(this.materialLabel38);
            this.tabConsultas.Controls.Add(this.materialLabel41);
            this.tabConsultas.Location = new System.Drawing.Point(4, 22);
            this.tabConsultas.Name = "tabConsultas";
            this.tabConsultas.Size = new System.Drawing.Size(1157, 705);
            this.tabConsultas.TabIndex = 6;
            this.tabConsultas.Text = "Consultas";
            this.tabConsultas.UseVisualStyleBackColor = true;
            this.tabConsultas.Click += new System.EventHandler(this.tabConsultas_Click);
            this.tabConsultas.Enter += new System.EventHandler(this.tabConsultas_Enter);
            // 
            // lblNombreMedicoConsulta
            // 
            this.lblNombreMedicoConsulta.AutoSize = true;
            this.lblNombreMedicoConsulta.Depth = 0;
            this.lblNombreMedicoConsulta.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblNombreMedicoConsulta.ForeColor = System.Drawing.Color.Transparent;
            this.lblNombreMedicoConsulta.Location = new System.Drawing.Point(196, 109);
            this.lblNombreMedicoConsulta.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblNombreMedicoConsulta.Name = "lblNombreMedicoConsulta";
            this.lblNombreMedicoConsulta.Size = new System.Drawing.Size(53, 19);
            this.lblNombreMedicoConsulta.TabIndex = 81;
            this.lblNombreMedicoConsulta.Text = "Medico";
            // 
            // txtObservaciones
            // 
            this.txtObservaciones.AnimateReadOnly = false;
            this.txtObservaciones.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtObservaciones.Depth = 0;
            this.txtObservaciones.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtObservaciones.LeadingIcon = null;
            this.txtObservaciones.Location = new System.Drawing.Point(755, 90);
            this.txtObservaciones.MaxLength = 50;
            this.txtObservaciones.MouseState = MaterialSkin.MouseState.OUT;
            this.txtObservaciones.Multiline = false;
            this.txtObservaciones.Name = "txtObservaciones";
            this.txtObservaciones.Size = new System.Drawing.Size(345, 36);
            this.txtObservaciones.TabIndex = 80;
            this.txtObservaciones.Text = "";
            this.txtObservaciones.TrailingIcon = null;
            this.txtObservaciones.UseTallSize = false;
            // 
            // materialLabel29
            // 
            this.materialLabel29.AutoSize = true;
            this.materialLabel29.Depth = 0;
            this.materialLabel29.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel29.ForeColor = System.Drawing.Color.Transparent;
            this.materialLabel29.Location = new System.Drawing.Point(647, 109);
            this.materialLabel29.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel29.Name = "materialLabel29";
            this.materialLabel29.Size = new System.Drawing.Size(92, 19);
            this.materialLabel29.TabIndex = 79;
            this.materialLabel29.Text = "Tratamiento:";
            // 
            // txtTratamiento
            // 
            this.txtTratamiento.AnimateReadOnly = false;
            this.txtTratamiento.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTratamiento.Depth = 0;
            this.txtTratamiento.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtTratamiento.LeadingIcon = null;
            this.txtTratamiento.Location = new System.Drawing.Point(755, 48);
            this.txtTratamiento.MaxLength = 50;
            this.txtTratamiento.MouseState = MaterialSkin.MouseState.OUT;
            this.txtTratamiento.Multiline = false;
            this.txtTratamiento.Name = "txtTratamiento";
            this.txtTratamiento.Size = new System.Drawing.Size(345, 36);
            this.txtTratamiento.TabIndex = 78;
            this.txtTratamiento.Text = "";
            this.txtTratamiento.TrailingIcon = null;
            this.txtTratamiento.UseTallSize = false;
            // 
            // txtDiagnostico
            // 
            this.txtDiagnostico.AnimateReadOnly = false;
            this.txtDiagnostico.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDiagnostico.Depth = 0;
            this.txtDiagnostico.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtDiagnostico.LeadingIcon = null;
            this.txtDiagnostico.Location = new System.Drawing.Point(755, 3);
            this.txtDiagnostico.MaxLength = 50;
            this.txtDiagnostico.MouseState = MaterialSkin.MouseState.OUT;
            this.txtDiagnostico.Multiline = false;
            this.txtDiagnostico.Name = "txtDiagnostico";
            this.txtDiagnostico.Size = new System.Drawing.Size(345, 36);
            this.txtDiagnostico.TabIndex = 77;
            this.txtDiagnostico.Text = "";
            this.txtDiagnostico.TrailingIcon = null;
            this.txtDiagnostico.UseTallSize = false;
            // 
            // materialLabel42
            // 
            this.materialLabel42.AutoSize = true;
            this.materialLabel42.Depth = 0;
            this.materialLabel42.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel42.Location = new System.Drawing.Point(647, 17);
            this.materialLabel42.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel42.Name = "materialLabel42";
            this.materialLabel42.Size = new System.Drawing.Size(86, 19);
            this.materialLabel42.TabIndex = 76;
            this.materialLabel42.Text = "Diagnostico";
            // 
            // materialLabel19
            // 
            this.materialLabel19.AutoSize = true;
            this.materialLabel19.Depth = 0;
            this.materialLabel19.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel19.ForeColor = System.Drawing.Color.Transparent;
            this.materialLabel19.Location = new System.Drawing.Point(647, 65);
            this.materialLabel19.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel19.Name = "materialLabel19";
            this.materialLabel19.Size = new System.Drawing.Size(92, 19);
            this.materialLabel19.TabIndex = 72;
            this.materialLabel19.Text = "Tratamiento:";
            // 
            // materialButton1
            // 
            this.materialButton1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.materialButton1.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.materialButton1.Depth = 0;
            this.materialButton1.HighEmphasis = true;
            this.materialButton1.Icon = null;
            this.materialButton1.Location = new System.Drawing.Point(225, 187);
            this.materialButton1.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.materialButton1.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialButton1.Name = "materialButton1";
            this.materialButton1.NoAccentTextColor = System.Drawing.Color.Empty;
            this.materialButton1.Size = new System.Drawing.Size(88, 36);
            this.materialButton1.TabIndex = 71;
            this.materialButton1.Text = "Eliminar";
            this.materialButton1.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.materialButton1.UseAccentColor = false;
            this.materialButton1.UseVisualStyleBackColor = true;
            // 
            // materialButton2
            // 
            this.materialButton2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.materialButton2.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.materialButton2.Depth = 0;
            this.materialButton2.HighEmphasis = true;
            this.materialButton2.Icon = null;
            this.materialButton2.Location = new System.Drawing.Point(150, 187);
            this.materialButton2.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.materialButton2.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialButton2.Name = "materialButton2";
            this.materialButton2.NoAccentTextColor = System.Drawing.Color.Empty;
            this.materialButton2.Size = new System.Drawing.Size(67, 36);
            this.materialButton2.TabIndex = 70;
            this.materialButton2.Text = "Crear";
            this.materialButton2.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.materialButton2.UseAccentColor = false;
            this.materialButton2.UseVisualStyleBackColor = true;
            this.materialButton2.Click += new System.EventHandler(this.materialButton2_Click);
            // 
            // materialButton3
            // 
            this.materialButton3.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.materialButton3.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.materialButton3.Depth = 0;
            this.materialButton3.HighEmphasis = true;
            this.materialButton3.Icon = null;
            this.materialButton3.Location = new System.Drawing.Point(65, 187);
            this.materialButton3.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.materialButton3.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialButton3.Name = "materialButton3";
            this.materialButton3.NoAccentTextColor = System.Drawing.Color.Empty;
            this.materialButton3.Size = new System.Drawing.Size(77, 36);
            this.materialButton3.TabIndex = 69;
            this.materialButton3.Text = "Buscar";
            this.materialButton3.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.materialButton3.UseAccentColor = false;
            this.materialButton3.UseVisualStyleBackColor = true;
            this.materialButton3.Click += new System.EventHandler(this.materialButton3_Click);
            // 
            // cbbCitasConsulta
            // 
            this.cbbCitasConsulta.AutoResize = false;
            this.cbbCitasConsulta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cbbCitasConsulta.Depth = 0;
            this.cbbCitasConsulta.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.cbbCitasConsulta.DropDownHeight = 118;
            this.cbbCitasConsulta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbCitasConsulta.DropDownWidth = 121;
            this.cbbCitasConsulta.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.cbbCitasConsulta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cbbCitasConsulta.FormattingEnabled = true;
            this.cbbCitasConsulta.IntegralHeight = false;
            this.cbbCitasConsulta.ItemHeight = 29;
            this.cbbCitasConsulta.Location = new System.Drawing.Point(193, 17);
            this.cbbCitasConsulta.MaxDropDownItems = 4;
            this.cbbCitasConsulta.MouseState = MaterialSkin.MouseState.OUT;
            this.cbbCitasConsulta.Name = "cbbCitasConsulta";
            this.cbbCitasConsulta.Size = new System.Drawing.Size(345, 35);
            this.cbbCitasConsulta.StartIndex = 0;
            this.cbbCitasConsulta.TabIndex = 68;
            this.cbbCitasConsulta.UseTallSize = false;
            // 
            // lblNombrePacienteConsulta
            // 
            this.lblNombrePacienteConsulta.AutoSize = true;
            this.lblNombrePacienteConsulta.Depth = 0;
            this.lblNombrePacienteConsulta.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblNombrePacienteConsulta.Location = new System.Drawing.Point(194, 65);
            this.lblNombrePacienteConsulta.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblNombrePacienteConsulta.Name = "lblNombrePacienteConsulta";
            this.lblNombrePacienteConsulta.Size = new System.Drawing.Size(57, 19);
            this.lblNombrePacienteConsulta.TabIndex = 67;
            this.lblNombrePacienteConsulta.Text = "Nombre";
            // 
            // materialLabel26
            // 
            this.materialLabel26.AutoSize = true;
            this.materialLabel26.Depth = 0;
            this.materialLabel26.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel26.ForeColor = System.Drawing.Color.Transparent;
            this.materialLabel26.Location = new System.Drawing.Point(196, 159);
            this.materialLabel26.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel26.Name = "materialLabel26";
            this.materialLabel26.Size = new System.Drawing.Size(43, 19);
            this.materialLabel26.TabIndex = 66;
            this.materialLabel26.Text = "******";
            // 
            // materialLabel27
            // 
            this.materialLabel27.AutoSize = true;
            this.materialLabel27.Depth = 0;
            this.materialLabel27.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel27.Location = new System.Drawing.Point(194, -20);
            this.materialLabel27.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel27.Name = "materialLabel27";
            this.materialLabel27.Size = new System.Drawing.Size(55, 19);
            this.materialLabel27.TabIndex = 65;
            this.materialLabel27.Text = "Código ";
            // 
            // dgvConsultas
            // 
            this.dgvConsultas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvConsultas.Location = new System.Drawing.Point(4, 232);
            this.dgvConsultas.Name = "dgvConsultas";
            this.dgvConsultas.Size = new System.Drawing.Size(1148, 493);
            this.dgvConsultas.TabIndex = 64;
            this.dgvConsultas.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.s);
            this.dgvConsultas.SelectionChanged += new System.EventHandler(this.dataGridView1_SelectionChanged);
            // 
            // materialLabel31
            // 
            this.materialLabel31.AutoSize = true;
            this.materialLabel31.Depth = 0;
            this.materialLabel31.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel31.ForeColor = System.Drawing.Color.Transparent;
            this.materialLabel31.Location = new System.Drawing.Point(52, 159);
            this.materialLabel31.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel31.Name = "materialLabel31";
            this.materialLabel31.Size = new System.Drawing.Size(134, 19);
            this.materialLabel31.TabIndex = 61;
            this.materialLabel31.Text = "Fecha de atención:";
            // 
            // materialLabel32
            // 
            this.materialLabel32.AutoSize = true;
            this.materialLabel32.Depth = 0;
            this.materialLabel32.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel32.ForeColor = System.Drawing.Color.Transparent;
            this.materialLabel32.Location = new System.Drawing.Point(69, 109);
            this.materialLabel32.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel32.Name = "materialLabel32";
            this.materialLabel32.Size = new System.Drawing.Size(117, 19);
            this.materialLabel32.TabIndex = 59;
            this.materialLabel32.Text = "Nombre médico:";
            this.materialLabel32.Click += new System.EventHandler(this.materialLabel32_Click);
            // 
            // materialLabel37
            // 
            this.materialLabel37.AutoSize = true;
            this.materialLabel37.Depth = 0;
            this.materialLabel37.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel37.ForeColor = System.Drawing.Color.Transparent;
            this.materialLabel37.Location = new System.Drawing.Point(67, 65);
            this.materialLabel37.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel37.Name = "materialLabel37";
            this.materialLabel37.Size = new System.Drawing.Size(119, 19);
            this.materialLabel37.TabIndex = 58;
            this.materialLabel37.Text = "Código paciente:";
            // 
            // materialLabel38
            // 
            this.materialLabel38.AutoSize = true;
            this.materialLabel38.Depth = 0;
            this.materialLabel38.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel38.Location = new System.Drawing.Point(80, -20);
            this.materialLabel38.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel38.Name = "materialLabel38";
            this.materialLabel38.Size = new System.Drawing.Size(106, 19);
            this.materialLabel38.TabIndex = 57;
            this.materialLabel38.Text = "Código de cita:";
            // 
            // materialLabel41
            // 
            this.materialLabel41.AutoSize = true;
            this.materialLabel41.Depth = 0;
            this.materialLabel41.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel41.ForeColor = System.Drawing.Color.Transparent;
            this.materialLabel41.Location = new System.Drawing.Point(101, 17);
            this.materialLabel41.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel41.Name = "materialLabel41";
            this.materialLabel41.Size = new System.Drawing.Size(85, 19);
            this.materialLabel41.TabIndex = 56;
            this.materialLabel41.Text = "Código cita:";
            // 
            // tabPagos
            // 
            this.tabPagos.Controls.Add(this.btnCrearPago);
            this.tabPagos.Controls.Add(this.btnBuscarConsultaCtia);
            this.tabPagos.Controls.Add(this.cbbIdConsultaPago);
            this.tabPagos.Controls.Add(this.nuMontoPago);
            this.tabPagos.Controls.Add(this.materialLabel39);
            this.tabPagos.Controls.Add(this.lblCodigoPacientePago);
            this.tabPagos.Controls.Add(this.dgvPagos);
            this.tabPagos.Controls.Add(this.cbbTipoPago);
            this.tabPagos.Controls.Add(this.materialLabel16);
            this.tabPagos.Controls.Add(this.materialLabel20);
            this.tabPagos.Controls.Add(this.materialLabel22);
            this.tabPagos.Controls.Add(this.materialLabel23);
            this.tabPagos.Controls.Add(this.materialLabel24);
            this.tabPagos.Location = new System.Drawing.Point(4, 22);
            this.tabPagos.Name = "tabPagos";
            this.tabPagos.Size = new System.Drawing.Size(1157, 705);
            this.tabPagos.TabIndex = 2;
            this.tabPagos.Text = "Pagos";
            this.tabPagos.UseVisualStyleBackColor = true;
            this.tabPagos.Click += new System.EventHandler(this.tabPagos_Click);
            this.tabPagos.Enter += new System.EventHandler(this.tabPagos_Enter);
            // 
            // cbbIdConsultaPago
            // 
            this.cbbIdConsultaPago.AutoResize = false;
            this.cbbIdConsultaPago.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cbbIdConsultaPago.Depth = 0;
            this.cbbIdConsultaPago.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.cbbIdConsultaPago.DropDownHeight = 118;
            this.cbbIdConsultaPago.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbIdConsultaPago.DropDownWidth = 121;
            this.cbbIdConsultaPago.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.cbbIdConsultaPago.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cbbIdConsultaPago.FormattingEnabled = true;
            this.cbbIdConsultaPago.IntegralHeight = false;
            this.cbbIdConsultaPago.ItemHeight = 29;
            this.cbbIdConsultaPago.Location = new System.Drawing.Point(195, 77);
            this.cbbIdConsultaPago.MaxDropDownItems = 4;
            this.cbbIdConsultaPago.MouseState = MaterialSkin.MouseState.OUT;
            this.cbbIdConsultaPago.Name = "cbbIdConsultaPago";
            this.cbbIdConsultaPago.Size = new System.Drawing.Size(345, 35);
            this.cbbIdConsultaPago.StartIndex = 0;
            this.cbbIdConsultaPago.TabIndex = 47;
            this.cbbIdConsultaPago.UseTallSize = false;
            // 
            // nuMontoPago
            // 
            this.nuMontoPago.Location = new System.Drawing.Point(716, 132);
            this.nuMontoPago.Name = "nuMontoPago";
            this.nuMontoPago.Size = new System.Drawing.Size(120, 20);
            this.nuMontoPago.TabIndex = 44;
            // 
            // materialLabel39
            // 
            this.materialLabel39.AutoSize = true;
            this.materialLabel39.Depth = 0;
            this.materialLabel39.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel39.Location = new System.Drawing.Point(192, 8);
            this.materialLabel39.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel39.Name = "materialLabel39";
            this.materialLabel39.Size = new System.Drawing.Size(144, 19);
            this.materialLabel39.TabIndex = 42;
            this.materialLabel39.Text = "Código del paciente:";
            // 
            // lblCodigoPacientePago
            // 
            this.lblCodigoPacientePago.AutoSize = true;
            this.lblCodigoPacientePago.Depth = 0;
            this.lblCodigoPacientePago.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCodigoPacientePago.Location = new System.Drawing.Point(192, 45);
            this.lblCodigoPacientePago.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblCodigoPacientePago.Name = "lblCodigoPacientePago";
            this.lblCodigoPacientePago.Size = new System.Drawing.Size(144, 19);
            this.lblCodigoPacientePago.TabIndex = 39;
            this.lblCodigoPacientePago.Text = "Código del paciente:";
            // 
            // dgvPagos
            // 
            this.dgvPagos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPagos.Location = new System.Drawing.Point(3, 253);
            this.dgvPagos.Name = "dgvPagos";
            this.dgvPagos.Size = new System.Drawing.Size(1148, 449);
            this.dgvPagos.TabIndex = 38;
            // 
            // cbbTipoPago
            // 
            this.cbbTipoPago.AutoCompleteCustomSource.AddRange(new string[] {
            "Efectivo",
            "Tarjeta",
            "Transferencia"});
            this.cbbTipoPago.AutoResize = false;
            this.cbbTipoPago.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cbbTipoPago.Depth = 0;
            this.cbbTipoPago.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.cbbTipoPago.DropDownHeight = 118;
            this.cbbTipoPago.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbTipoPago.DropDownWidth = 121;
            this.cbbTipoPago.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.cbbTipoPago.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cbbTipoPago.FormattingEnabled = true;
            this.cbbTipoPago.IntegralHeight = false;
            this.cbbTipoPago.ItemHeight = 29;
            this.cbbTipoPago.Items.AddRange(new object[] {
            "Efectivo",
            "Tarjeta",
            "Transferencia"});
            this.cbbTipoPago.Location = new System.Drawing.Point(716, 183);
            this.cbbTipoPago.MaxDropDownItems = 4;
            this.cbbTipoPago.MouseState = MaterialSkin.MouseState.OUT;
            this.cbbTipoPago.Name = "cbbTipoPago";
            this.cbbTipoPago.Size = new System.Drawing.Size(345, 35);
            this.cbbTipoPago.StartIndex = 0;
            this.cbbTipoPago.TabIndex = 36;
            this.cbbTipoPago.UseTallSize = false;
            // 
            // materialLabel16
            // 
            this.materialLabel16.AutoSize = true;
            this.materialLabel16.Depth = 0;
            this.materialLabel16.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel16.ForeColor = System.Drawing.Color.Transparent;
            this.materialLabel16.Location = new System.Drawing.Point(598, 187);
            this.materialLabel16.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel16.Name = "materialLabel16";
            this.materialLabel16.Size = new System.Drawing.Size(112, 19);
            this.materialLabel16.TabIndex = 32;
            this.materialLabel16.Text = "Forma de pago:";
            // 
            // materialLabel20
            // 
            this.materialLabel20.AutoSize = true;
            this.materialLabel20.Depth = 0;
            this.materialLabel20.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel20.ForeColor = System.Drawing.Color.Transparent;
            this.materialLabel20.Location = new System.Drawing.Point(573, 133);
            this.materialLabel20.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel20.Name = "materialLabel20";
            this.materialLabel20.Size = new System.Drawing.Size(137, 19);
            this.materialLabel20.TabIndex = 28;
            this.materialLabel20.Text = "Monto de consulta:";
            // 
            // materialLabel22
            // 
            this.materialLabel22.AutoSize = true;
            this.materialLabel22.Depth = 0;
            this.materialLabel22.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel22.ForeColor = System.Drawing.Color.Transparent;
            this.materialLabel22.Location = new System.Drawing.Point(40, 93);
            this.materialLabel22.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel22.Name = "materialLabel22";
            this.materialLabel22.Size = new System.Drawing.Size(141, 19);
            this.materialLabel22.TabIndex = 24;
            this.materialLabel22.Text = "Código de consulta:";
            // 
            // materialLabel23
            // 
            this.materialLabel23.AutoSize = true;
            this.materialLabel23.Depth = 0;
            this.materialLabel23.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel23.Location = new System.Drawing.Point(64, 8);
            this.materialLabel23.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel23.Name = "materialLabel23";
            this.materialLabel23.Size = new System.Drawing.Size(116, 19);
            this.materialLabel23.TabIndex = 22;
            this.materialLabel23.Text = "Código de pago:";
            // 
            // materialLabel24
            // 
            this.materialLabel24.AutoSize = true;
            this.materialLabel24.Depth = 0;
            this.materialLabel24.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel24.ForeColor = System.Drawing.Color.Transparent;
            this.materialLabel24.Location = new System.Drawing.Point(36, 45);
            this.materialLabel24.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel24.Name = "materialLabel24";
            this.materialLabel24.Size = new System.Drawing.Size(144, 19);
            this.materialLabel24.TabIndex = 21;
            this.materialLabel24.Text = "Código del paciente:";
            // 
            // materialTabSelector1
            // 
            this.materialTabSelector1.BaseTabControl = this.materialTabControl1;
            this.materialTabSelector1.CharacterCasing = MaterialSkin.Controls.MaterialTabSelector.CustomCharacterCasing.Normal;
            this.materialTabSelector1.Depth = 0;
            this.materialTabSelector1.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialTabSelector1.Location = new System.Drawing.Point(-7, 58);
            this.materialTabSelector1.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialTabSelector1.Name = "materialTabSelector1";
            this.materialTabSelector1.Size = new System.Drawing.Size(1182, 35);
            this.materialTabSelector1.TabIndex = 21;
            this.materialTabSelector1.Text = "materialTabSelector1";
            this.materialTabSelector1.Click += new System.EventHandler(this.materialTabSelector1_Click);
            // 
            // btnCrearPago
            // 
            this.btnCrearPago.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnCrearPago.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnCrearPago.Depth = 0;
            this.btnCrearPago.HighEmphasis = true;
            this.btnCrearPago.Icon = null;
            this.btnCrearPago.Location = new System.Drawing.Point(152, 187);
            this.btnCrearPago.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnCrearPago.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnCrearPago.Name = "btnCrearPago";
            this.btnCrearPago.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnCrearPago.Size = new System.Drawing.Size(67, 36);
            this.btnCrearPago.TabIndex = 73;
            this.btnCrearPago.Text = "Crear";
            this.btnCrearPago.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnCrearPago.UseAccentColor = false;
            this.btnCrearPago.UseVisualStyleBackColor = true;
            this.btnCrearPago.Click += new System.EventHandler(this.btnCrearPago_Click);
            // 
            // btnBuscarConsultaCtia
            // 
            this.btnBuscarConsultaCtia.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnBuscarConsultaCtia.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnBuscarConsultaCtia.Depth = 0;
            this.btnBuscarConsultaCtia.HighEmphasis = true;
            this.btnBuscarConsultaCtia.Icon = null;
            this.btnBuscarConsultaCtia.Location = new System.Drawing.Point(67, 187);
            this.btnBuscarConsultaCtia.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnBuscarConsultaCtia.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnBuscarConsultaCtia.Name = "btnBuscarConsultaCtia";
            this.btnBuscarConsultaCtia.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnBuscarConsultaCtia.Size = new System.Drawing.Size(77, 36);
            this.btnBuscarConsultaCtia.TabIndex = 72;
            this.btnBuscarConsultaCtia.Text = "Buscar";
            this.btnBuscarConsultaCtia.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnBuscarConsultaCtia.UseAccentColor = false;
            this.btnBuscarConsultaCtia.UseVisualStyleBackColor = true;
            this.btnBuscarConsultaCtia.Click += new System.EventHandler(this.btnBuscarConsultaCtia_Click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1172, 819);
            this.Controls.Add(this.materialTabSelector1);
            this.Controls.Add(this.materialTabControl1);
            this.Name = "Form2";
            this.Text = "Form2";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.tabCitas.ResumeLayout(false);
            this.tabCitas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCitas)).EndInit();
            this.materialTabControl1.ResumeLayout(false);
            this.tabPacientes.ResumeLayout(false);
            this.tabPacientes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPacientes)).EndInit();
            this.tabConsultas.ResumeLayout(false);
            this.tabConsultas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConsultas)).EndInit();
            this.tabPagos.ResumeLayout(false);
            this.tabPagos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nuMontoPago)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPagos)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabPage tabCitas;
        private System.Windows.Forms.TabPage tabUsuarios;
        private MaterialSkin.Controls.MaterialTabControl materialTabControl1;
        private System.Windows.Forms.TabPage tabPacientes;
        private MaterialSkin.Controls.MaterialLabel lblCodigoActual;
        private MaterialSkin.Controls.MaterialLabel materialLabel11;
        private MaterialSkin.Controls.MaterialLabel txtIdPaciente;
        private System.Windows.Forms.DataGridView dgvPacientes;
        private MaterialSkin.Controls.MaterialComboBox cbbTipoS;
        private MaterialSkin.Controls.MaterialComboBox cbbEstadoP;
        private MaterialSkin.Controls.MaterialComboBox cbbGenero;
        private MaterialSkin.Controls.MaterialTextBox txtDireccion;
        private MaterialSkin.Controls.MaterialTextBox txtTelefono;
        private MaterialSkin.Controls.MaterialLabel materialLabel9;
        private MaterialSkin.Controls.MaterialLabel materialLabel8;
        private MaterialSkin.Controls.MaterialLabel materialLabel7;
        private MaterialSkin.Controls.MaterialLabel materialLabel6;
        private MaterialSkin.Controls.MaterialLabel materialLabel5;
        private System.Windows.Forms.DateTimePicker dtpFechaN;
        private MaterialSkin.Controls.MaterialLabel materialLabel4;
        private MaterialSkin.Controls.MaterialTextBox txtDpi;
        private MaterialSkin.Controls.MaterialLabel materialLabel3;
        private MaterialSkin.Controls.MaterialTextBox txtNombrePaciente;
        private MaterialSkin.Controls.MaterialLabel materialLabel2;
        private MaterialSkin.Controls.MaterialLabel materialLabel1;
        private System.Windows.Forms.TabPage tabPagos;
        private MaterialSkin.Controls.MaterialTabSelector materialTabSelector1;
        private MaterialSkin.Controls.MaterialLabel lblCodigoPacientePago;
        private DataGridView dgvPagos;
        private MaterialSkin.Controls.MaterialComboBox cbbTipoPago;
        private MaterialSkin.Controls.MaterialLabel materialLabel16;
        private MaterialSkin.Controls.MaterialLabel materialLabel20;
        private MaterialSkin.Controls.MaterialLabel materialLabel22;
        private MaterialSkin.Controls.MaterialLabel materialLabel23;
        private MaterialSkin.Controls.MaterialLabel materialLabel24;
        private MaterialSkin.Controls.MaterialLabel lblCodigoCita;
        private DataGridView dgvCitas;
        private MaterialSkin.Controls.MaterialComboBox cbbMedico;
        private MaterialSkin.Controls.MaterialLabel materialLabel28;
        private DateTimePicker dtpCita;
        private MaterialSkin.Controls.MaterialLabel materialLabel33;
        private MaterialSkin.Controls.MaterialLabel materialLabel34;
        private MaterialSkin.Controls.MaterialLabel materialLabel35;
        private MaterialSkin.Controls.MaterialLabel materialLabel36;
        private MaterialSkin.Controls.MaterialLabel materialLabel39;
        private NumericUpDown nuMontoPago;
        private MaterialSkin.Controls.MaterialButton btnEliminar;
        private MaterialSkin.Controls.MaterialButton btnActualizar;
        private MaterialSkin.Controls.MaterialButton btnAgregar;
        private MaterialSkin.Controls.MaterialLabel lblNombrePacienteC;
        private MaterialSkin.Controls.MaterialComboBox cbbCodigoPacienteC;
        private MaterialSkin.Controls.MaterialButton btnEliminarCita;
        private MaterialSkin.Controls.MaterialButton btnCrearCita;
        private MaterialSkin.Controls.MaterialButton btnBuscarPaciente;
        private MaterialSkin.Controls.MaterialButton btnLimpiarCamposPacientes;
        private MaterialSkin.Controls.MaterialComboBox cbbEspecialidad;
        private MaterialSkin.Controls.MaterialLabel materialLabel10;
        private MaterialSkin.Controls.MaterialLabel materialLabel12;
        private MaterialSkin.Controls.MaterialComboBox cbbEstadoCitaP;
        private TabPage tabConsultas;
        private MaterialSkin.Controls.MaterialLabel materialLabel19;
        private MaterialSkin.Controls.MaterialButton materialButton1;
        private MaterialSkin.Controls.MaterialButton materialButton2;
        private MaterialSkin.Controls.MaterialButton materialButton3;
        private MaterialSkin.Controls.MaterialComboBox cbbCitasConsulta;
        private MaterialSkin.Controls.MaterialLabel lblNombrePacienteConsulta;
        private MaterialSkin.Controls.MaterialLabel materialLabel26;
        private MaterialSkin.Controls.MaterialLabel materialLabel27;
        private DataGridView dgvConsultas;
        private MaterialSkin.Controls.MaterialLabel materialLabel31;
        private MaterialSkin.Controls.MaterialLabel materialLabel32;
        private MaterialSkin.Controls.MaterialLabel materialLabel37;
        private MaterialSkin.Controls.MaterialLabel materialLabel38;
        private MaterialSkin.Controls.MaterialLabel materialLabel41;
        private MaterialSkin.Controls.MaterialLabel materialLabel42;
        private MaterialSkin.Controls.MaterialTextBox txtDiagnostico;
        private MaterialSkin.Controls.MaterialLabel lblNombreMedicoConsulta;
        private MaterialSkin.Controls.MaterialTextBox txtObservaciones;
        private MaterialSkin.Controls.MaterialLabel materialLabel29;
        private MaterialSkin.Controls.MaterialTextBox txtTratamiento;
        private MaterialSkin.Controls.MaterialComboBox cbbIdConsultaPago;
        private MaterialSkin.Controls.MaterialButton btnCrearPago;
        private MaterialSkin.Controls.MaterialButton btnBuscarConsultaCtia;
    }
}