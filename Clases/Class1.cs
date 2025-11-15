using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Pacientes
    {
        public int idPaciente { get; set; }
        public string nombrePaciente { get; set; }
        public string dpi { get; set; }
        public DateTime fechaNacimiento { get; set; }
        public string telefono { get; set; }
        public string direccion { get; set; }
        public string genero { get; set; }
        public DateTime fechaIngreso { get; set; }
        public string estado { get; set; }
        public string tipoSangre { get; set; }
        public bool activo { get; set; }
        // 
        public Pacientes()
        {
        }

        // 
        public Pacientes(
            string nombrePaciente,
            string dpi,
            DateTime fechaNacimiento,
            string telefono,
            string direccion,
            string genero,
            DateTime fechaIngreso,
            string estado,
            string tipoSangre,
            bool activo)
        {

            this.nombrePaciente = nombrePaciente;
            this.dpi = dpi;
            this.fechaNacimiento = fechaNacimiento;
            this.telefono = telefono;
            this.direccion = direccion;
            this.genero = genero;
            this.fechaIngreso = fechaIngreso;
            this.estado = estado;
            this.tipoSangre = tipoSangre;
            this.activo = activo;
        }
    }
    public class CitasMedicas
    {
        public int idCita { get; set; }
        public int idPaciente { get; set; }
        public DateTime fechaCita { get; set; }
        public string horaCita { get; set; }
        public string especialidad { get; set; }
        public string medicoAsignado { get; set; }
        public string estado { get; set; }

        public CitasMedicas()
        {
        }
        public CitasMedicas(
            int idPaciente,
            DateTime fechaCita,
            string especialidad,
            string medicoAsignado,
            string estado)
        {
            this.idPaciente = idPaciente;
            this.fechaCita = fechaCita;
            this.horaCita = horaCita;
            this.especialidad = especialidad;
            this.medicoAsignado = medicoAsignado;
            this.estado = estado;
        }

    }
    public class ConsultasMedicas
    {
        public int idConsulta { get; set; }
        public int idCita { get; set; }
        public int idPaciente { get; set; }
        public DateTime fechaAtencion { get; set; }
        public string diagnostico { get; set; }
        public string tratamiento { get; set; }
        public string observaciones { get; set; }
        public string nombreMedico  { get; set; }
    }
    public class Pagos
    {
        public int idPago { get; set; }
        public int idPaciente { get; set; }
        public int idConsulta { get; set; }
        public DateTime fechaPago { get; set; }
        public decimal monto { get; set; }
        public string estadoPago { get; set; }
        public string formaPago { get; set; }

    }
    public class Medicos
    {
        public int idMedico { get; set; }
        public string nombreMedico { get; set; }

    }
    public class Class1
    {
    }
}
