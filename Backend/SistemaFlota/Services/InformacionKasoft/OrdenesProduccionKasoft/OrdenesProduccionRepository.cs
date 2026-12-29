using MySqlConnector;
using SistemaFlota.DTOs.InformacionKasoft;

namespace SistemaFlota.Services.InformacionKasoft.OrdenesProduccionKasoft
{
    public class OrdenesProduccionRepository
        : IOrdenesProduccionRepository
    {
        private readonly string _connectionString;

        public OrdenesProduccionRepository(
            IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("EmpresaConnection")
                ?? throw new InvalidOperationException(
                    "No está configurada EmpresaConnection.");
        }

        public async Task<OrdenesProduccionDto?> ObtenerPorNumeroAsync(
            int numeroOrden)
        {
            if (numeroOrden <= 0)
                return null;

            const string sql = @"
                SELECT *
                FROM v_inv_ordenesproduccion
                WHERE Numop = @numeroOrden
                LIMIT 1;";

            await using var conexion =
                new MySqlConnection(_connectionString);

            await conexion.OpenAsync();

            await using var comando =
                new MySqlCommand(sql, conexion);

            comando.Parameters.Add(
                "@numeroOrden", MySqlDbType.Int32).Value = numeroOrden;

            await using var reader =
                await comando.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return null;

            return new OrdenesProduccionDto
            {
                Numop = Convert.ToInt32(reader["Numop"]),
                Fechaop = Convert.ToDateTime(reader["Fechaop"]),
                Horaop = TimeSpan.Parse(reader["Horaop"].ToString()!),
                Cliente = Convert.ToDouble(reader["Cliente"]),
                Nombrecliente =
                    Convert.ToString(reader["Nombrecliente"]) ?? string.Empty,
                Refer =
                    Convert.ToString(reader["Refer"]) ?? string.Empty,
                Descrip = reader["Descrip"] == DBNull.Value
                    ? null
                    : Convert.ToString(reader["Descrip"]),
                Canprog = Convert.ToDouble(reader["Canprog"]),
                Um = Convert.ToString(reader["Um"]) ?? string.Empty
            };
        }

        public async Task<OrdenesProduccionDto?> ObtenerPorReferenciaAsync(
    string referencia)
        {
            if (string.IsNullOrWhiteSpace(referencia))
                return null;

            const string sql = @"
        SELECT
            Numop,
            Fechaop,
            Horaop,
            Cliente,
            Nombrecliente,
            Refer,
            Descrip,
            Canprog,
            Um
        FROM v_inv_ordenesproduccion
        WHERE TRIM(Refer) = @referencia
        LIMIT 1;";

            await using var conexion =
                new MySqlConnection(_connectionString);

            await conexion.OpenAsync();

            await using var comando =
                new MySqlCommand(sql, conexion);

            comando.Parameters.AddWithValue(
                "@referencia",
                referencia.Trim()
            );

            await using var reader =
                await comando.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return null;

            return new OrdenesProduccionDto
            {
                Numop = Convert.ToInt32(reader["Numop"]),
                Fechaop = Convert.ToDateTime(reader["Fechaop"]),
                Horaop = TimeSpan.Parse(reader["Horaop"].ToString()!),
                Cliente = Convert.ToDouble(reader["Cliente"]),
                Nombrecliente = Convert.ToString(reader["Nombrecliente"]) ?? string.Empty,
                Refer = Convert.ToString(reader["Refer"]) ?? string.Empty,
                Descrip = reader["Descrip"] == DBNull.Value
                    ? null
                    : Convert.ToString(reader["Descrip"]),
                Canprog = Convert.ToDouble(reader["Canprog"]),
                Um = Convert.ToString(reader["Um"]) ?? string.Empty
            };
        }
    }
}
