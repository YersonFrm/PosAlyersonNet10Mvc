using PosAyG.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace PosAyG.Dominio.Interfaz;

public interface ICajasCoretesRepositorio
{
    Task<CortesCajas?> GetByIdAsync(Guid id);
    IQueryable<CortesCajas> GetQueryable();
}
