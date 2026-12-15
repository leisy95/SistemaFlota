using SistemaFlota.DTOs.Produccion.PlanosMecanicos.Perforadores;

namespace SistemaFlota.Services.Produccion.PlanosMecanicos.Perforadores
{
    public interface IPerforadorService
    {
        Task<List<PerforadorDto>> ObtenerAsync();

        Task<PerforadorDto?> ObtenerPorIdAsync(int id);

        Task<PerforadorDto> CrearAsync(CrearPerforadorDto dto);

        Task<bool> ActualizarAsync(
            int id,
            ActualizarPerforadorDto dto);

        Task<bool> EliminarAsync(int id);
    }
}
