using SistemaFlota.DTOs.Produccion.PlanosMecanicos.Perforadores;

namespace SistemaFlota.Services.Produccion.PlanosMecanicos.Perforadores.DistribucionPerforadores
{
    public interface IDistribucionPerforadoresService
    {
        Task<List<DistribucionPerforadoresDto>> ObtenerAsync();

        Task<DistribucionPerforadoresDto?> ObtenerPorIdAsync(int id);

        Task<DistribucionPerforadoresDto> CrearAsync(
            CrearDistribucionPerforadoresDto dto);

        Task<DistribucionPerforadoresDto?> ActualizarAsync(
            int id,
            CrearDistribucionPerforadoresDto dto);

        Task<bool> EliminarAsync(int id);
    }
}
