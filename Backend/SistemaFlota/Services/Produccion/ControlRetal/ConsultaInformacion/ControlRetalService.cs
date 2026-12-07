using MySqlConnector;
using SistemaFlota.DTOs.Produccion.ControlRetal;
using SistemaFlota.Services.Referencias;
using SistemaFlota.Services.Referencias.CodigosReferencias;

namespace SistemaFlota.Services.Produccion.ControlRetal.ConsultaInformacion
{
    public class ControlRetalService : IControlRetalService
    {
        private readonly string _connectionString;
        private readonly IReferenciaDecoderService _referenciaDecoder;

        public ControlRetalService(
            IConfiguration configuration,
            IReferenciaDecoderService referenciaDecoder)
        {
            _connectionString = configuration
                .GetConnectionString("EmpresaConnection")
                ?? throw new InvalidOperationException(
                    "No está configurada la conexión EmpresaConnection."
                );

            _referenciaDecoder = referenciaDecoder;
        }

        public async Task<ConsultarOrdenControlRetalDto?> ObtenerReferenciaPorOrdenAsync(int numop)
        {
            await using var conexion = new MySqlConnection(_connectionString);

            await conexion.OpenAsync();

            const string sql = @"
                SELECT numop, refer
                FROM v_inv_ordenesproduccion
                WHERE numop = @numop
                LIMIT 1;
            ";

            await using var comando = new MySqlCommand(sql, conexion);

            comando.Parameters.AddWithValue("@numop", numop);

            await using var reader = await comando.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return null;

            var referencia = reader["refer"]?.ToString() ?? string.Empty;

            var decodificada = _referenciaDecoder.Decodificar(referencia);

            return new ConsultarOrdenControlRetalDto
            {
                Numop = Convert.ToInt32(reader["numop"]),
                Refer = referencia,
                ReferenciaDecodificada = decodificada.ToDto()
            };
        }
    }
}