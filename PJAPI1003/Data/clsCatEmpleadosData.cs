using PJAPI1003.Models.catEmpleado;
using System.Data;
using System.Data.SqlClient;

namespace PJAPI1003.Data
{
    public class clsCatEmpleadosData
    {

        private readonly string conexion;
        public clsCatEmpleadosData(IConfiguration configuration)
        {
            conexion = configuration.GetConnectionString("CadenaSQL")!;
        }

        public async Task<List<clsCatEmpleado>> ListaEmpleados()
        {
            List<clsCatEmpleado> lista = new List<clsCatEmpleado>();
            using (var con = new SqlConnection(conexion))
            {
                await con.OpenAsync();
                SqlCommand cmd = new SqlCommand("sp_listaEmpleado", con);
                cmd.CommandType = CommandType.StoredProcedure;
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        lista.Add(new clsCatEmpleado
                        {
                            intIdEmpleado = Convert.ToInt32(reader["IDEMPLEADO"]),
                            strNombreCompleto = reader["NOMBRECOMPLETO"].ToString(),
                            strCorreo = reader["CORREO"].ToString(),
                            dblSueldo = Convert.ToDouble(reader["SUELDO"]),
                            strFechaContratacion = reader["FECHACONTRATO"].ToString(),
                            strEstatus = reader["ESTATUS"].ToString()
                        });
                    }
                }
            }
            return lista;
        }

        public async Task<clsCatEmpleado> ObtenerEmpleado(int pintIdEmpleado)
        {

            clsCatEmpleado objEmpleado = new clsCatEmpleado();

            using (var con = new SqlConnection(conexion))
            {
                await con.OpenAsync();
                SqlCommand cmd = new SqlCommand("sp_obtenerEmpleado", con);

                cmd.Parameters.AddWithValue("@IdEmpleado", pintIdEmpleado);

                cmd.CommandType = CommandType.StoredProcedure;
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        objEmpleado = new clsCatEmpleado
                        {
                            intIdEmpleado = Convert.ToInt32(reader["IDEMPLEADO"]),
                            strNombreCompleto = reader["NOMBRECOMPLETO"].ToString(),
                            strCorreo = reader["CORREO"].ToString(),
                            dblSueldo = Convert.ToDouble(reader["SUELDO"]),
                            strFechaContratacion = reader["FECHACONTRATO"].ToString(),
                            strEstatus = reader["ESTATUS"].ToString()
                        };
                    }
                }

            }
            return objEmpleado;
        }

        public async Task<bool> CrearEmpleado(clsCatEmpleado pobjCatEmpelado)
        {
            bool bolRespuesta = true;

            using (var con = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("sp_crearEmpleado", con);

                cmd.Parameters.AddWithValue("@NombreCompleto", pobjCatEmpelado.strNombreCompleto);
                cmd.Parameters.AddWithValue("@Correo", pobjCatEmpelado.strCorreo);
                cmd.Parameters.AddWithValue("@Sueldo", pobjCatEmpelado.dblSueldo);
                cmd.Parameters.AddWithValue("@FechaContrato", pobjCatEmpelado.strFechaContratacion);
                cmd.Parameters.AddWithValue("@Estatus", pobjCatEmpelado.strEstatus);

                cmd.CommandType = CommandType.StoredProcedure;

                try
                {
                    await con.OpenAsync();
                    bolRespuesta = await cmd.ExecuteNonQueryAsync() > 0 ? true : false;
                }
                catch (Exception ex)
                {
                    return false;
                }
            }
            return bolRespuesta;
        }

        public async Task<bool> EditarEmpleado(clsCatEmpleado pobjCatEmpelado)
        {
            bool bolRespuesta = true;

            using (var con = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("sp_editarEmpleado", con);

                cmd.Parameters.AddWithValue("@IdEmpleado", pobjCatEmpelado.intIdEmpleado);
                cmd.Parameters.AddWithValue("@NombreCompleto", pobjCatEmpelado.strNombreCompleto);
                cmd.Parameters.AddWithValue("@Correo", pobjCatEmpelado.strCorreo);
                cmd.Parameters.AddWithValue("@Sueldo", pobjCatEmpelado.dblSueldo);
                cmd.Parameters.AddWithValue("@FechaContrato", pobjCatEmpelado.strFechaContratacion);
                cmd.Parameters.AddWithValue("@Estatus", pobjCatEmpelado.strEstatus);

                cmd.CommandType = CommandType.StoredProcedure;

                try
                {
                    await con.OpenAsync();
                    bolRespuesta = await cmd.ExecuteNonQueryAsync() > 0 ? true : false;
                }
                catch (Exception ex)
                {
                    return false;
                }
            }
            return bolRespuesta;
        }

        public async Task<bool> EliminarEmpleado(clsCatEmpleado pintIdEmpelado)
        {
            bool bolRespuesta = true;

            using (var con = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("sp_eliminarEmpleado", con);

                cmd.Parameters.AddWithValue("@IdEmpleado", pintIdEmpelado);

                cmd.CommandType = CommandType.StoredProcedure;

                try
                {
                    await con.OpenAsync();
                    bolRespuesta = await cmd.ExecuteNonQueryAsync() > 0 ? true : false;
                }
                catch (Exception ex)
                {
                    return false;
                }
            }
            return bolRespuesta;
        }

        internal async Task<bool> EliminarEmpleado(int idEmpleado)
        {
            throw new NotImplementedException();
        }
    }
}