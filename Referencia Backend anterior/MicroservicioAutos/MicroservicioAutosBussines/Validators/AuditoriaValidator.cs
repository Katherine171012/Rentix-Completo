using System.Collections.Generic;
using MicroservicioAutosBusiness.DTOs.Auditoria;

namespace MicroservicioAutosBusiness.Validators
{
    public static class AuditoriaValidator
    {
        public static IReadOnlyCollection<string> ValidarFiltro(AuditoriaFiltroRequest filtro)
        {
            var errors = new List<string>();

            if (filtro.PageNumber <= 0)
                errors.Add("El número de página debe ser mayor a cero.");

            if (filtro.PageSize <= 0)
                errors.Add("El tamaño de página debe ser mayor a cero.");

            return errors.AsReadOnly();
        }
    }
}
