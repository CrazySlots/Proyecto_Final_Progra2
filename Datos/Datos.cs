using Clases;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Datos
{
    public class DatosDAL
    {
        private string sqlConnection;
        public DatosDAL()
        {
            sqlConnection = "Data Source=DESKTOP-6ALDOIS; Initial Catalog=ProyectoFinalProgra2; Integrated Security=True;";
        }
        public bool RegistrarPacientes(Pacientes pacienteINFO)
        {
            try
            {
                string spName = "RegistrarPacientes";
                using (SqlConnection connection = new SqlConnection(sqlConnection))
                {
                    using (SqlCommand cmd = new SqlCommand(spName, connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@NombrePaciente", SqlDbType.VarChar, 64).Value = pacienteINFO.nombrePaciente;
                        cmd.Parameters.Add("@DPIPaciente", SqlDbType.VarChar, 64).Value = pacienteINFO.dpi;
                        cmd.Parameters.Add("@FechaNacimiento", SqlDbType.VarChar, 10).Value = pacienteINFO.fechaNacimiento;
                        cmd.Parameters.Add("@TelefonoPaciente", SqlDbType.VarChar, 64).Value = pacienteINFO.telefono;
                        cmd.Parameters.Add("@DireccionPaciente", SqlDbType.VarChar, 128).Value = pacienteINFO.direccion;
                        cmd.Parameters.Add("@GeneroPaciente", SqlDbType.VarChar, 16).Value = pacienteINFO.genero;
                        cmd.Parameters.Add("@FechaDeIngresoPaciente", SqlDbType.VarChar, 64).Value = pacienteINFO.fechaIngreso;
                        cmd.Parameters.Add("@TipoSangrePaciente", SqlDbType.VarChar, 15).Value = pacienteINFO.tipoSangre;
                        cmd.Parameters.Add("@EstadoPaciente", SqlDbType.VarChar, 64).Value = pacienteINFO.estado;
                        connection.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error en la base d edatos: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error general: " + ex.Message, ex);
            }
        }
        public DataTable ListarPacientes()
        {
            try
            {
                string spName = "ListarPacientes";
                using (SqlConnection connection = new SqlConnection(sqlConnection))
                {
                    using (SqlCommand cmd = new SqlCommand(spName, connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        connection.Open();
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            return dt;

                        }

                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error en la base d edatos: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error general: " + ex.Message, ex);
            }
        }
        public bool ActualizarPacientes(Pacientes pacienteINFO)
        {
            try
            {
                string spName = "ActualizarPaciente";
                using (SqlConnection connection = new SqlConnection(sqlConnection))
                {
                    using (SqlCommand cmd = new SqlCommand(spName, connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@IdPaciente", SqlDbType.Int).Value = pacienteINFO.idPaciente;
                        cmd.Parameters.Add("@NombrePaciente", SqlDbType.VarChar, 64).Value = pacienteINFO.nombrePaciente;
                        cmd.Parameters.Add("@DPIPaciente", SqlDbType.VarChar, 64).Value = pacienteINFO.dpi;
                        cmd.Parameters.Add("@FechaNacimiento", SqlDbType.VarChar, 10).Value = pacienteINFO.fechaNacimiento;
                        cmd.Parameters.Add("@TelefonoPaciente", SqlDbType.VarChar, 64).Value = pacienteINFO.telefono;
                        cmd.Parameters.Add("@DireccionPaciente", SqlDbType.VarChar, 128).Value = pacienteINFO.direccion;
                        cmd.Parameters.Add("@GeneroPaciente", SqlDbType.VarChar, 16).Value = pacienteINFO.genero;
                        cmd.Parameters.Add("@FechaDeIngresoPaciente", SqlDbType.VarChar, 64).Value = pacienteINFO.fechaIngreso;
                        cmd.Parameters.Add("@TipoSangrePaciente", SqlDbType.VarChar, 15).Value = pacienteINFO.tipoSangre;
                        cmd.Parameters.Add("@EstadoPaciente", SqlDbType.VarChar, 64).Value = pacienteINFO.estado;
                        connection.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error en la base d edatos: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error general: " + ex.Message, ex);
            }
        }

        public List<int> ListaIdPacientes()
        {
            try
            {
                var lista = new List<int>();
                string spName = "ListarPacientesCombo";
                using (SqlConnection connection = new SqlConnection(sqlConnection))
                {
                    using (SqlCommand cmd = new SqlCommand(spName, connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        connection.Open();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                if (!reader.IsDBNull(0)) lista.Add(reader.GetInt32(0));
                            }
                            return lista;

                        }

                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error en la base d edatos: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error general: " + ex.Message, ex);
            }
        }
        public Pacientes EncontrarPaciente(int idPaciente)
        {
            try
            {
                string spName = "EncontrarPaciente";
                using (SqlConnection connection = new SqlConnection(sqlConnection))
                using (SqlCommand cmd = new SqlCommand(spName, connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@IdPaciente", SqlDbType.Int).Value = idPaciente;

                    connection.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read()) return null;

           
                        int ordId = reader.GetOrdinal("IdPaciente");
                        int ordNombre = reader.GetOrdinal("NombrePaciente");
                        int ordDpi = reader.GetOrdinal("DPIPaciente");
                        int ordFechaN = reader.GetOrdinal("FechaNacimiento");
                        int ordTelefono = reader.GetOrdinal("TelefonoPaciente");
                        int ordDireccion = reader.GetOrdinal("DireccionPaciente");
                        int ordGenero = reader.GetOrdinal("GeneroPaciente");
                        int ordTipoS = reader.GetOrdinal("TipoSangrePaciente");
                        int ordFechaIngreso = reader.GetOrdinal("FechaDeIngresoPaciente");
                        int ordEstado = reader.GetOrdinal("EstadoPaciente");

                        var p = new Pacientes();

                        p.idPaciente = (!reader.IsDBNull(ordId)) ? reader.GetInt32(ordId) : 0;
                        p.nombrePaciente = (!reader.IsDBNull(ordNombre)) ? reader.GetString(ordNombre) : string.Empty;
                        p.dpi = (!reader.IsDBNull(ordDpi)) ? reader.GetString(ordDpi) : string.Empty;
                        p.fechaNacimiento = (!reader.IsDBNull(ordFechaN)) ? reader.GetDateTime(ordFechaN) : default(DateTime);
                        p.telefono = (!reader.IsDBNull(ordTelefono)) ? reader.GetString(ordTelefono) : string.Empty;
                        p.direccion = (!reader.IsDBNull(ordDireccion)) ? reader.GetString(ordDireccion) : string.Empty;
                        p.genero = (!reader.IsDBNull(ordGenero)) ? reader.GetString(ordGenero) : string.Empty;
                        p.tipoSangre = (!reader.IsDBNull(ordTipoS)) ? reader.GetString(ordTipoS) : string.Empty;
                        p.fechaIngreso = (!reader.IsDBNull(ordFechaIngreso)) ? reader.GetDateTime(ordFechaIngreso) : default(DateTime);
                        p.estado = (!reader.IsDBNull(ordEstado)) ? reader.GetString(ordEstado) : string.Empty;

                        return p;
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error en la base de datos: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error general: " + ex.Message, ex);
            }
        }

        public bool RegistrarCitaMedica(CitasMedicas citaINFO)
        {
            try
            {
                string spName = "RegistrarCita";
                using (SqlConnection connection = new SqlConnection(sqlConnection))
                {
                    using (SqlCommand cmd = new SqlCommand(spName, connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@IdPaciente", SqlDbType.Int).Value = citaINFO.idPaciente;
                        cmd.Parameters.Add("@FechaHoraCita", SqlDbType.DateTime).Value = citaINFO.fechaCita;
                        cmd.Parameters.Add("@Especialidad", SqlDbType.VarChar, 64).Value = citaINFO.especialidad;
                        cmd.Parameters.Add("@NombreMedico", SqlDbType.VarChar, 64).Value = citaINFO.medicoAsignado;
                        cmd.Parameters.Add("@EstadoCita", SqlDbType.VarChar, 64).Value = citaINFO.estado;
                        connection.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error en la base d edatos: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error general: " + ex.Message, ex);
            }
        }
        public DataTable ListarCitas()
        {
            try
            {
                string spName = "ListarCitas";
                using (SqlConnection connection = new SqlConnection(sqlConnection))
                {
                    using (SqlCommand cmd = new SqlCommand(spName, connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        connection.Open();
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            return dt;

                        }

                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error en la base d edatos: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error general: " + ex.Message, ex);
            }
        }

        public List<int> ListaIdCitas()
        {
            try
            {
                var lista = new List<int>();
                string spName = "ListarCitasCombo";
                using (SqlConnection connection = new SqlConnection(sqlConnection))
                {
                    using (SqlCommand cmd = new SqlCommand(spName, connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        connection.Open();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                if (!reader.IsDBNull(0)) lista.Add(reader.GetInt32(0));
                            }
                            return lista;
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error en la base d edatos: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error general: " + ex.Message, ex);
            }
        }

        public CitasMedicas EncontrarCita(int idCita)
        {
            try
            {
                string spName = "EncontrarCita";
                using (SqlConnection connection = new SqlConnection(sqlConnection))
                {
                    using (SqlCommand cmd = new SqlCommand(spName, connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@IdCita", SqlDbType.Int).Value = idCita;

                        connection.Open();
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read()) return null;

                            int ordIdCita = reader.GetOrdinal("IdCita");
                            int ordIdPaciente = reader.GetOrdinal("IdPaciente");
                            int ordFechaCita = reader.GetOrdinal("FechaHoraCita");
                            int ordEspecialidad = reader.GetOrdinal("Especialidad");
                            int ordMedicoAsignado = reader.GetOrdinal("NombreMedico");
                            int ordEstado = reader.GetOrdinal("EstadoCita");
                            var c = new CitasMedicas();
                            c.idCita = (!reader.IsDBNull(ordIdCita)) ? reader.GetInt32(ordIdCita) : 0;
                            c.idPaciente = (!reader.IsDBNull(ordIdPaciente)) ? reader.GetInt32(ordIdPaciente) : 0;
                            c.fechaCita = (!reader.IsDBNull(ordFechaCita)) ? reader.GetDateTime(ordFechaCita) : default(DateTime);
                            c.especialidad = (!reader.IsDBNull(ordEspecialidad)) ? reader.GetString(ordEspecialidad) : string.Empty;
                            c.medicoAsignado = (!reader.IsDBNull(ordMedicoAsignado)) ? reader.GetString(ordMedicoAsignado) : string.Empty;
                            c.estado = (!reader.IsDBNull(ordEstado)) ? reader.GetString(ordEstado) : string.Empty;
                            return c;
                        }
                    }
                }

            }
            catch (SqlException ex)
            {
                throw new Exception("Error en la base d edatos: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error general: " + ex.Message, ex);
            }
        }

        public bool RegistrarConsultas(ConsultasMedicas consultaInfo)
        {
            try
            {
                string spName = "RegistrarConsultas";
                using (SqlConnection connection = new SqlConnection(sqlConnection))
                {
                    using (SqlCommand cmd = new SqlCommand(spName, connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@IdCita", SqlDbType.Int).Value = consultaInfo.idCita;
                        cmd.Parameters.Add("@IdPaciente", SqlDbType.Int).Value = consultaInfo.idPaciente;
                        cmd.Parameters.Add("@FechaAtencion", SqlDbType.DateTime).Value = consultaInfo.fechaAtencion;
                        cmd.Parameters.Add("@Diagnostico", SqlDbType.VarChar, 256).Value = consultaInfo.diagnostico;
                        cmd.Parameters.Add("@Tratamiento", SqlDbType.VarChar, 256).Value = consultaInfo.tratamiento;
                        cmd.Parameters.Add("@Observaciones", SqlDbType.VarChar, 512).Value = consultaInfo.observaciones;
                        cmd.Parameters.Add("@NombreMedico", SqlDbType.VarChar, 64).Value = consultaInfo.nombreMedico;
                        connection.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error en la base d edatos: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error general: " + ex.Message, ex);
            }

        }

        public DataTable ListarConsultas()
        {
            try
            {
                string spName = "ListarConsultas";
                using (SqlConnection connection = new SqlConnection(sqlConnection))
                {
                    using (SqlCommand cmd = new SqlCommand(spName, connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        connection.Open();
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error en la base d edatos: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error general: " + ex.Message, ex);
            }
        }

        public bool RegistrarPago(Pagos pagoINFO)
        {
            try
            {
                string spName = "RegistrarPagos";
                using (SqlConnection connection = new SqlConnection(sqlConnection))
                {
                    using (SqlCommand cmd = new SqlCommand(spName, connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@IdPaciente", SqlDbType.Int).Value = pagoINFO.idPaciente;
                        cmd.Parameters.Add("@IdConsulta", SqlDbType.Int).Value = pagoINFO.idConsulta;
                        cmd.Parameters.Add("@FechaPago", SqlDbType.DateTime).Value = pagoINFO.fechaPago;
                        cmd.Parameters.Add("@MontoPagado", SqlDbType.Decimal).Value = pagoINFO.monto;
                        cmd.Parameters.Add("@Estado", SqlDbType.VarChar, 64).Value = pagoINFO.estadoPago;
                        cmd.Parameters.Add("@FormaPago", SqlDbType.VarChar, 64).Value = pagoINFO.formaPago;
                        connection.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error en la base d edatos: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error general: " + ex.Message, ex);
            }
        }

        public List<int> ListaIdConsultas()
        {
            try
            {
                var lista = new List<int>();
                string spName = "ListarIdConsultas";
                using (SqlConnection connection = new SqlConnection(sqlConnection))
                {
                    using (SqlCommand cmd = new SqlCommand(spName, connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        connection.Open();
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                if (!reader.IsDBNull(0)) lista.Add(reader.GetInt32(0));
                            }
                            return lista;
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error en la base d edatos: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error general: " + ex.Message, ex);
            }

        }

        public ConsultasMedicas EncontrarConsulta(int idConsulta)
        {
            try
            {
                string spName = "EncontrarConsulta";
                using (SqlConnection connection = new SqlConnection(sqlConnection))
                {
                    using (SqlCommand cmd = new SqlCommand(spName, connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@IdConsulta", SqlDbType.Int).Value = idConsulta;
                        connection.Open();
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read()) return null;
                            int ordIdConsulta = reader.GetOrdinal("IdConsulta");
                            int ordIdCita = reader.GetOrdinal("IdCita");
                            int ordIdPaciente = reader.GetOrdinal("IdPaciente");
                            int ordFechaAtencion = reader.GetOrdinal("FechaAtencion");
                            int ordDiagnostico = reader.GetOrdinal("Diagnostico");
                            int ordTratamiento = reader.GetOrdinal("Tratamiento");
                            int ordObservaciones = reader.GetOrdinal("Observaciones");
                            int ordNombreMedico = reader.GetOrdinal("NombreMedico");
                            var c = new ConsultasMedicas();
                            c.idConsulta = (!reader.IsDBNull(ordIdConsulta)) ? reader.GetInt32(ordIdConsulta) : 0;
                            c.idCita = (!reader.IsDBNull(ordIdCita)) ? reader.GetInt32(ordIdCita) : 0;
                            c.idPaciente = (!reader.IsDBNull(ordIdPaciente)) ? reader.GetInt32(ordIdPaciente) : 0;
                            c.fechaAtencion = (!reader.IsDBNull(ordFechaAtencion)) ? reader.GetDateTime(ordFechaAtencion) : default(DateTime);
                            c.diagnostico = (!reader.IsDBNull(ordDiagnostico)) ? reader.GetString(ordDiagnostico) : string.Empty;
                            c.tratamiento = (!reader.IsDBNull(ordTratamiento)) ? reader.GetString(ordTratamiento) : string.Empty;
                            c.observaciones = (!reader.IsDBNull(ordObservaciones)) ? reader.GetString(ordObservaciones) : string.Empty;
                            c.nombreMedico = (!reader.IsDBNull(ordNombreMedico)) ? reader.GetString(ordNombreMedico) : string.Empty;
                            return c;
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error en la base d edatos: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error general: " + ex.Message, ex);
            }
        }

        public DataTable ListarPagos()
        {
            try
            {
                string spName = "ListarPagos";
                using (SqlConnection connection = new SqlConnection(sqlConnection))
                {
                    using (SqlCommand cmd = new SqlCommand(spName, connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        connection.Open();
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error en la base d edatos: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error general: " + ex.Message, ex);
            }
        }
    }

    }
