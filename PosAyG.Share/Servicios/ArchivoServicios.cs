using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using PosAyG.Dominio.Helpers;
using PosAyG.Dominio.Interfaz;
using PosAyG.Share.Helpers;

namespace PosAyG.Share.Servicios;

public class ArchivoServicios : BaseValidationShare, IArchivoServicios
{
    private readonly ArchivosConfig _config;

    public ArchivoServicios(IOptions<ArchivosConfig> config)
    {
        _config = config.Value;
    }

    public async Task<ValidationResult<string>> AddAsync(IFormFile archivo, string entidad, Guid entidadId)
    {
        return await EjecutarAsync<string>(async (resultado) =>
        {
            // ── Validaciones ─────────────────────────────────────────────────
            if (archivo == null || archivo.Length == 0)
            {
                resultado.Errors.Add(new ValidationFailure("Archivo", "El archivo está vacío."));
                return;
            }

            var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();

            if (!_config.ExtensionesPermitidas.Contains(extension))
            {
                resultado.Errors.Add(new ValidationFailure("Archivo",
                    $"Extensión no permitida. Solo se aceptan: {string.Join(", ", _config.ExtensionesPermitidas)}"));
                return;
            }

            var maxBytes = _config.MaxSizeMb * 1024 * 1024;
            if (archivo.Length > maxBytes)
            {
                resultado.Errors.Add(new ValidationFailure("Archivo",
                    $"El archivo supera el tamaño máximo permitido ({_config.MaxSizeMb} MB)."));
                return;
            }

            if (!EsImagenValida(archivo))
            {
                resultado.Errors.Add(new ValidationFailure("Archivo", "El archivo no es una imagen válida."));
                return;
            }

            // ── Construir ruta: {RutaBase}/{entidad}/{entidadId}/{archivo} ────
            var carpetaRelativa = Path.Combine(entidad.ToLowerInvariant(), entidadId.ToString());
            var carpetaCompleta = Path.Combine(_config.RutaBase, carpetaRelativa);

            if (!Directory.Exists(carpetaCompleta))
                Directory.CreateDirectory(carpetaCompleta);

            var nombreArchivo = $"{Guid.NewGuid()}{extension}";
            var rutaFisicaCompleta = Path.Combine(carpetaCompleta, nombreArchivo);

            using (var stream = new FileStream(rutaFisicaCompleta, FileMode.Create))
            {
                await archivo.CopyToAsync(stream);
            }

            resultado.Data = Path.Combine(carpetaRelativa, nombreArchivo).Replace("\\", "/");
        });
    }

    public async Task<ValidationResult<bool>> DeleteAsync(string rutaRelativa)
    {
        return await EjecutarAsync<bool>(async (resultado) =>
        {
            if (string.IsNullOrWhiteSpace(rutaRelativa))
            {
                resultado.Errors.Add(new ValidationFailure("Archivo", "Ruta no especificada."));
                return;
            }

            var rutaFisicaCompleta = Path.Combine(_config.RutaBase,
                rutaRelativa.Replace("/", Path.DirectorySeparatorChar.ToString()));

            if (!File.Exists(rutaFisicaCompleta))
            {
                resultado.Errors.Add(new ValidationFailure("Archivo", "El archivo no existe."));
                return;
            }

            File.Delete(rutaFisicaCompleta);
            resultado.Data = true;

            await Task.CompletedTask;
        });
    }

    private bool EsImagenValida(IFormFile archivo)
    {
        var firmasValidas = new Dictionary<string, List<byte[]>>
        {
            { ".jpg",  new() { new byte[] { 0xFF, 0xD8, 0xFF } } },
            { ".jpeg", new() { new byte[] { 0xFF, 0xD8, 0xFF } } },
            { ".png",  new() { new byte[] { 0x89, 0x50, 0x4E, 0x47 } } },
            { ".webp", new() { new byte[] { 0x52, 0x49, 0x46, 0x46 } } }
        };

        var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();

        if (!firmasValidas.TryGetValue(extension, out var firmas))
            return false;

        using var stream = archivo.OpenReadStream();
        var buffer = new byte[4];
        stream.Read(buffer, 0, buffer.Length);
        stream.Position = 0;

        return firmas.Any(firma => buffer.Take(firma.Length).SequenceEqual(firma));
    }
    
}