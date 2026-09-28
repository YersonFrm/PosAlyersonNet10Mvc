using System.Linq.Dynamic.Core;
using System.Reflection;

namespace PosAyG.Aplicacion.Helpers.Filtros;

public static class FiltroGenerico
{
    public static DtResult<T> AplicarFiltroGenerico<T>(this IQueryable<T> query,
                                                       DtParameters? dtParameters = null)
    {
        try
        {
            if (dtParameters == null)
            {
                return new DtResult<T>
                {
                    Draw = 0,
                    RecordsTotal = query.Count(),
                    RecordsFiltered = query.Count(),
                    Data = query.ToList()
                };
            }

            int totalRecords = query.Count();

            // ── 1. Filtro global ──────────────────────────────────────────────────
            if (!string.IsNullOrWhiteSpace(dtParameters.Search?.Value))
            {
                var searchTerm = dtParameters.Search.Value.ToLower();
                var predicateBuilder = new List<string>();
                var searchableColumns = dtParameters.Columns
                    .Where(c => c.Searchable && !string.IsNullOrWhiteSpace(c.Data))
                    .Select(c => c.Data)
                    .ToList();

                foreach (var columnData in searchableColumns)
                {
                    var property = typeof(T).GetProperty(columnData,
                        BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);

                    var escapedSearchTerm = searchTerm.Replace("\"", "\"\"");

                    if (property != null)
                    {
                        if (property.PropertyType == typeof(string))
                            predicateBuilder.Add($"({columnData} ?? \"\").ToLower().Contains(\"{escapedSearchTerm}\")");
                        else
                            predicateBuilder.Add($"(Convert.ToString({columnData}) ?? \"\").ToLower().Contains(\"{escapedSearchTerm}\")");
                    }
                }

                if (predicateBuilder.Any())
                    query = query.Where(string.Join(" or ", predicateBuilder));
            }

            // ← Total filtrado ANTES de paginar
            int totalFiltered = query.Count();

            // ── 2. Ordenación ─────────────────────────────────────────────────────
            if (dtParameters.Order != null && dtParameters.Order.Any())
            {
                var orderBys = new List<string>();
                foreach (var order in dtParameters.Order)
                {
                    var columnIndex = order.Column;
                    if (columnIndex >= 0 && columnIndex < dtParameters.Columns.Count())
                    {
                        var column = dtParameters.Columns[columnIndex];
                        if (column.Orderable && !string.IsNullOrWhiteSpace(column.Data))
                        {
                            var direction = order.Dir == DtOrderDir.Desc ? "descending" : "ascending";
                            orderBys.Add($"{column.Data} {direction}");
                        }
                    }
                }

                if (orderBys.Any())
                    query = query.OrderBy(string.Join(", ", orderBys));
            }

            // ── 3. Paginar ────────────────────────────────────────────────────────
            var data = query
                .Skip(dtParameters.Start)
                .Take(dtParameters.Length)
                .ToList();

            return new DtResult<T>
            {
                Draw = dtParameters.Draw,
                RecordsTotal = totalRecords,
                RecordsFiltered = totalFiltered, // ← total filtrado, no data.Count()
                Data = data
            };
        }
        catch (Exception ex)
        {
            throw;
        }
    }
}

