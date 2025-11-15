using Clases;
using MaterialSkin;
using MaterialSkin.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using Negocio;


namespace ProyectoFinal
{
    public partial class Form2 : MaterialForm
    {
        BLL bll = new BLL();

        public BindingList<Pacientes> pacientes = new BindingList<Pacientes>();
        public BindingList<CitasMedicas> citasMedicas = new BindingList<CitasMedicas>();
        public Form2()
        {
            
            InitializeComponent();
            var materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT; 
            materialSkinManager.ColorScheme = new ColorScheme(Primary.BlueGrey800, Primary.BlueGrey900, Primary.BlueGrey500, Accent.LightBlue200, TextShade.WHITE);
            
        }
        private void limpiarCampos()
        {
            txtIdPaciente.Text = "";
            txtNombrePaciente.Text = "";
            txtDpi.Text = "";
            dtpFechaN.Text = "";
            txtTelefono.Text = "";
            txtDireccion.Text = "";
            cbbGenero.Text = "";
            cbbEstadoP.Text = "";
            cbbTipoS.Text = "";
        }
        private void limpiarCamposCitas()
        {
            cbbCodigoPacienteC.Text = "";
            lblNombrePacienteC.Text = "";
            dtpCita.Text = "";
            cbbEspecialidad.Text = "";
            cbbMedico.Text = "";
        }
        private void limpiarCamposPago()
        {
            cbbIdConsultaPago.Text = "";
            lblCodigoPacientePago.Text = "";
            nuMontoPago.Value = 0;
            cbbTipoPago.Text = "";
        }
        private void cargarGridCitas()
        {
            Console.WriteLine("cargando2");
            DataTable dt = new DataTable();
            dt = bll.ListarCitas();
            dgvCitas.DataSource = dt;
            dgvCitas.Refresh();
        }
        private void cargarGrid()
        {
            Console.WriteLine("cargando1");
            DataTable dt = new DataTable();
            dt = bll.ListarPacientes();

            dgvPacientes.DataSource = dt;
            dgvPacientes.Refresh();

        }
        private void cargarGridConsultas()
        {
            Console.WriteLine("cargando3");
            DataTable dt = new DataTable();
            dt = bll.ListarConsultas();
            dgvConsultas.DataSource = dt;
            dgvConsultas.Refresh();
        }
        private void cargarGridPagos()
        {
            Console.WriteLine("cargando4");
            DataTable dt = new DataTable();
            dt = bll.ListarPagos();
            dgvPagos.DataSource = dt;
            dgvPagos.Refresh();
        }

        private void materialLabel1_Click(object sender, EventArgs e)
        {

        }

        private void materialLabel23_Click(object sender, EventArgs e)
        {

        }

        private void tabPagos_Click(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            
            configurarDgvPacientes();
            configurarDgvCitas();
            configurarDgvConsultas();
            configurarDgvPagos();
            cargarGrid();
            cargarGridCitas();
            cargarGridConsultas();
            cargarGridPagos();
            dgvPacientes.ClearSelection();
            limpiarCamposCitas();
            limpiarCampos();
            limpiarCamposConsulta();
            limpiarCamposPago();

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombrePaciente.Text))
            {
                MessageBox.Show("Id and Name are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Console.WriteLine();

            Pacientes paciente = new Pacientes
            {
                nombrePaciente = txtNombrePaciente.Text.Trim(),
                dpi = txtDpi.Text.Trim(),
                fechaNacimiento = dtpFechaN.Value.Date,
                telefono = txtTelefono.Text.Trim(),
                direccion = txtDireccion.Text.Trim(),
                genero = cbbGenero.Text.Trim(),
                fechaIngreso = DateTime.Now, 
                estado = cbbEstadoP.Text.Trim(),
                tipoSangre = cbbTipoS.Text.Trim(),
                activo = true
            };
            if (bll.RegistrarPacientes(paciente))
            {
                cargarGrid();
                limpiarCampos();
                dgvPacientes.ClearSelection();
            }
        }

        private void tabCitas_Click(object sender, EventArgs e)
        {

        }

        private void materialTabSelector1_Click(object sender, EventArgs e)
        {
            
        }

        private void btnBuscarPaciente_Click(object sender, EventArgs e)
        {
            Pacientes p = bll.EncontrarPaciente(int.Parse(cbbCodigoPacienteC.Text.Trim()));
            if (p!=null)
            {
                lblNombrePacienteC.Text = p.nombrePaciente;
            }
        }

        private void btnCrearCita_Click(object sender, EventArgs e)
        {
            CitasMedicas cita = new CitasMedicas
            {
                idPaciente = int.Parse(cbbCodigoPacienteC.Text.Trim()),
                fechaCita = dtpCita.Value.Date,
                especialidad = cbbEspecialidad.Text.Trim(),
                medicoAsignado = cbbMedico.Text.Trim(),
                estado=cbbEspecialidad.Text.Trim()

            };

            if (bll.RegistrarCitas(cita))
            {
                cargarGridCitas();
                limpiarCamposCitas();
                dgvCitas.ClearSelection();
            }
        }

        private void dgvPacientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void configurarDgvPacientes()
        {
            dgvPacientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPacientes.MultiSelect = false;
            dgvPacientes.ReadOnly = true;
            dgvPacientes.AllowUserToAddRows = false;
            dgvPacientes.AllowUserToDeleteRows = false;
            dgvPacientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void configurarDgvCitas()
        {
            dgvCitas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCitas.MultiSelect = false;
            dgvCitas.ReadOnly = true;
            dgvCitas.AllowUserToAddRows = false;
            dgvCitas.AllowUserToDeleteRows = false;
            dgvCitas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void configurarDgvConsultas()
        {
            dgvConsultas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvConsultas.MultiSelect = false;
            dgvConsultas.ReadOnly = true;
            dgvConsultas.AllowUserToAddRows = false;
            dgvConsultas.AllowUserToDeleteRows = false;
            dgvConsultas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void configurarDgvPagos()
        {
            dgvPagos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPagos.MultiSelect = false;
            dgvPagos.ReadOnly = true;
            dgvPagos.AllowUserToAddRows = false;
            dgvPagos.AllowUserToDeleteRows = false;
            dgvPagos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPacientes.SelectedRows.Count == 0) return;
            if (dgvPacientes.CurrentRow == null || dgvPacientes.CurrentRow.Index < 0) return;
            cargarSeleccionConsulta();
        }
        private void dgvPacientes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPacientes.SelectedRows.Count==0)return;
            if (dgvPacientes.CurrentRow==null||dgvPacientes.CurrentRow.Index<0) return;
            cargarSeleccionPaciente();
        }
        private void cargarSeleccionConsulta()
        {
            if (dgvConsultas.SelectedRows.Count == 0) return;
            var current = dgvConsultas.CurrentRow;
            if (current == null || current.Index < 0) return;
            var rowView = current.DataBoundItem as System.Data.DataRowView;
            if (rowView != null)
            {
                var row = rowView.Row;

                return;
            }
        }
        private void cargarSeleccionPaciente()
        {
            if (dgvPacientes.SelectedRows.Count == 0) return;
            var current = dgvPacientes.CurrentRow;
            if (current == null || current.Index < 0) return;

            var rowView = current.DataBoundItem as System.Data.DataRowView;
            if (rowView != null)
            {
                var row = rowView.Row;
                txtIdPaciente.Text = SafeCol(row, "idPaciente");
                txtNombrePaciente.Text = SafeCol(row, "nombrePaciente");
                txtDpi.Text = SafeCol(row, "DPIPaciente");
                dtpFechaN.Text = SafeCol(row, "fechaNacimiento");
                txtTelefono.Text = SafeCol(row, "telefonoPaciente");
                txtDireccion.Text = SafeCol(row, "direccionPaciente");
                cbbGenero.Text = SafeCol(row, "generoPaciente");
                cbbEstadoP.Text = SafeCol(row, "estadoPaciente");
                cbbTipoS.Text = SafeCol(row, "tipoSangrePaciente");
                return;
            }

            string SafeCol(System.Data.DataRow r, string colName)
            {
                if (r.Table.Columns.Contains(colName) && r[colName] != DBNull.Value)
                    return r[colName].ToString();
                return string.Empty;
            }
        }

        private void tabPacientes_Click(object sender, EventArgs e)
        {

        }

        private void btnLimpiarCamposPacientes_Click(object sender, EventArgs e)
        {
            dgvPacientes.ClearSelection();
            limpiarCampos();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            Pacientes paciente = new Pacientes
            {
                idPaciente = int.Parse(txtIdPaciente.Text.Trim()),
                nombrePaciente = txtNombrePaciente.Text.Trim(),
                dpi = txtDpi.Text.Trim(),
                fechaNacimiento = dtpFechaN.Value.Date,
                telefono = txtTelefono.Text.Trim(),
                direccion = txtDireccion.Text.Trim(),
                genero = cbbGenero.Text.Trim(),
                fechaIngreso = DateTime.Now,
                estado = cbbEstadoP.Text.Trim(),
                tipoSangre = cbbTipoS.Text.Trim(),
                activo = true
            };
            if (bll.ActualizarPacientes(paciente))
            {
                cargarGrid();
                limpiarCampos();
                dgvPacientes.ClearSelection();
            }
        }

        private void tabCitas_Enter_1(object sender, EventArgs e)
        {
            cargarComboBoxPacientes();
        }
        public void cargarComboBoxPacientes()
        {
            cbbCodigoPacienteC.Items.Clear();
            List<int> listaPacientes = bll.ObtenerPacientes();
            foreach (var item in listaPacientes)
            {
                Console.WriteLine("Cargando paciente: " + item);
                cbbCodigoPacienteC.Items.Add(item);
            }
        }

        private void lblDiagnostico_Click(object sender, EventArgs e)
        {

        }

        private void materialLabel12_Click(object sender, EventArgs e)
        {

        }

        private void cargarSeleccionCita()
        {
            if (dgvCitas.SelectedRows.Count == 0) return;
            var current = dgvCitas.CurrentRow;
            if (current == null || current.Index < 0) return;
            var rowView = current.DataBoundItem as System.Data.DataRowView;
            if (rowView != null)
            {
                var row = rowView.Row;
                lblCodigoCita.Text = SafeCol(row, "idCita");
                cbbCodigoPacienteC.Text = SafeCol(row, "idPaciente");
                dtpCita.Text = SafeCol(row, "fechaHoraCita");
                cbbEspecialidad.Text = SafeCol(row, "Especialidad");
                cbbMedico.Text = SafeCol(row, "NombreMedico");
                cbbEstadoCitaP.Text = SafeCol(row, "EstadoCita");
                return;
            }
            string SafeCol(System.Data.DataRow r, string colName)
            {
                if (r.Table.Columns.Contains(colName) && r[colName] != DBNull.Value)
                    return r[colName].ToString();
                return string.Empty;
            }
        }
        private void dgvCitas_SelectionChanged(object sender, EventArgs e)
        {
            if(dgvCitas.SelectedRows.Count==0)return;
            if (dgvCitas.CurrentRow == null || dgvCitas.CurrentRow.Index < 0) return;
            cargarSeleccionCita();
        }

        private void materialLabel32_Click(object sender, EventArgs e)
        {

        }

        private void materialTabControl1_Enter(object sender, EventArgs e)
        {
            
        }

        private void tabConsultas_Enter(object sender, EventArgs e)
        {
            List<int> listaCitas = bll.ObtenerCitas();
            if (listaCitas.Count > 0)
            {
                cbbCitasConsulta.Items.Clear();
                foreach (var item in listaCitas)
                {
                    Console.WriteLine("Cargando cita: " + item);
                    cbbCitasConsulta.Items.Add(item);
                }
            }
        }

        private void materialButton2_Click(object sender, EventArgs e)
        {
            ConsultasMedicas consulta = new ConsultasMedicas
            {
                idCita = int.Parse(cbbCitasConsulta.Text.Trim()),
                idPaciente = int.Parse(lblNombrePacienteC.Text.Trim()),
                fechaAtencion = DateTime.Now,
                diagnostico = txtDiagnostico.Text.Trim(),
                tratamiento = txtTratamiento.Text.Trim(),
                observaciones = txtObservaciones.Text.Trim(),
                nombreMedico = lblNombreMedicoConsulta.Text.Trim()
            };
            if (bll.RegistrarConsultas(consulta))
            {
                
                limpiarCamposConsulta();
                cargarGridConsultas();
                dgvConsultas.ClearSelection();

            }
        }

        private void limpiarCamposConsulta()
        {
            cbbCitasConsulta.Text = "";
            lblNombrePacienteC.Text = "";
            lblNombreMedicoConsulta.Text = "";
            txtDiagnostico.Text = "";
            txtTratamiento.Text = "";
            txtObservaciones.Text = "";
        }
        private void materialButton3_Click(object sender, EventArgs e)
        {
            CitasMedicas citasMedicas = bll.EncontrarCita(int.Parse(cbbCitasConsulta.Text.Trim()));
            if (citasMedicas != null)
            {
                lblNombrePacienteC.Text = citasMedicas.idPaciente.ToString();
                lblNombreMedicoConsulta.Text = citasMedicas.medicoAsignado;
            }
        }

        private void s(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tabConsultas_Click(object sender, EventArgs e)
        {

        }

        private void tabPagos_Enter(object sender, EventArgs e)
        {
            List<int> listaCitas = bll.ObtenerCitas();
            if (listaCitas.Count > 0)
            {
                cbbIdConsultaPago.Items.Clear();
                foreach (var item in listaCitas)
                {
                    Console.WriteLine("Cargando cita: " + item);
                    cbbIdConsultaPago.Items.Add(item);
                }
            }
        }

        private void btnBuscarConsultaCtia_Click(object sender, EventArgs e)
        {
            ConsultasMedicas consultas = bll.EncontrarConsulta(int.Parse(cbbIdConsultaPago.Text.Trim()));
            if (consultas != null)
            {
                lblCodigoPacientePago.Text = consultas.idPaciente.ToString();
            }
        }

        private void btnCrearPago_Click(object sender, EventArgs e)
        {
            Pagos pago = new Pagos
            {
                idPaciente = int.Parse(lblCodigoPacientePago.Text.Trim()),
                idConsulta = int.Parse(cbbIdConsultaPago.Text.Trim()),
                fechaPago = DateTime.Now,
                monto = decimal.Parse(nuMontoPago.Text.Trim()),
                estadoPago = "Pagado",
                formaPago = cbbTipoPago.Text.Trim()
            };
            if (bll.RegistrarPagos(pago))
            {
                limpiarCamposPago();
                cargarGridPagos();
                dgvPagos.ClearSelection();
            }
        }
    }
}
