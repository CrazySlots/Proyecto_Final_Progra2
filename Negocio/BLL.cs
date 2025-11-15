using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clases;
using Datos;
using System.Data;

namespace Negocio
{
    public class BLL
    {
        DatosDAL datosDal = new DatosDAL();
        public bool RegistrarPacientes(Pacientes pacienteINFO)
        {
            return datosDal.RegistrarPacientes(pacienteINFO);
        }
        public DataTable ListarPacientes()
        {
            return datosDal.ListarPacientes();
        }
        public bool ActualizarPacientes(Pacientes pacienteINFO)
        {
            return datosDal.ActualizarPacientes(pacienteINFO);
        }

        public List<int> ObtenerPacientes()
        {
            return datosDal.ListaIdPacientes();
        }
        public Pacientes EncontrarPaciente(int idPaciente)
        {
            return datosDal.EncontrarPaciente(idPaciente);
        }
        public bool RegistrarCitas(CitasMedicas citaINFO)
        {
            return datosDal.RegistrarCitaMedica(citaINFO);
        }
        public DataTable ListarCitas()
        {
            return datosDal.ListarCitas();
        }
        public bool RegistrarConsultas(ConsultasMedicas consultaINFO)
        {
            return datosDal.RegistrarConsultas(consultaINFO);
        }

        public bool RegistrarPagos(Pagos pagoINFO)
        {
            return datosDal.RegistrarPago(pagoINFO);
        }

        public List<int> ObtenerCitas()
        {
            return datosDal.ListaIdCitas();
        }

        public CitasMedicas EncontrarCita(int idCita)
        {
            return datosDal.EncontrarCita(idCita);
        }
        public DataTable ListarConsultas()
        {
            return datosDal.ListarConsultas();
        }

        public List <int> ListarIdConsultas()
        {
            return datosDal.ListaIdConsultas();
        }

        public ConsultasMedicas EncontrarConsulta(int idConsulta)
        {
            return datosDal.EncontrarConsulta(idConsulta);
        }

        public bool RegistrarPAgos(Pagos pagoINFO)
        {
            return datosDal.RegistrarPago(pagoINFO);
        }
        public DataTable ListarPagos()
        {
            return datosDal.ListarPagos();
        }
    }
}
