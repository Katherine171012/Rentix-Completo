using System;

namespace MicroservicioAutosBusiness.Helpers
{
    public static class ReservaPrecioHelper
    {
        /// <summary>
        /// Días de cobro inclusivos según fechas calendario en la zona indicada (inicio y fin convertidos desde UTC).
        /// </summary>
        public static int CalcularDiasAlquilerInclusiveUtc(DateTime inicioUtc, DateTime finUtc, string? zonaHorariaId)
        {
            var tz = ResolverZona(zonaHorariaId);
            var inicio = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(inicioUtc, DateTimeKind.Utc), tz).Date;
            var fin = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(finUtc, DateTimeKind.Utc), tz).Date;
            var dias = (fin - inicio).Days + 1;
            return Math.Max(1, dias);
        }

        private static TimeZoneInfo ResolverZona(string? zonaHorariaId)
        {
            if (string.IsNullOrWhiteSpace(zonaHorariaId))
                return TimeZoneInfo.Utc;
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById(zonaHorariaId.Trim());
            }
            catch
            {
                return TimeZoneInfo.Utc;
            }
        }
    }
}
