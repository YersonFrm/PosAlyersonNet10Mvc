using Microsoft.AspNetCore.Http;
using PosAyG.Dominio.Helpers;

namespace PosAyG.Dominio.Interfaz;

public interface IArchivoServicios
{
    Task<ValidationResult<string>> AddAsync(IFormFile archivo, string entidad, Guid entidadId);
    Task<ValidationResult<bool>> DeleteAsync(string rutaRelativa);
}
