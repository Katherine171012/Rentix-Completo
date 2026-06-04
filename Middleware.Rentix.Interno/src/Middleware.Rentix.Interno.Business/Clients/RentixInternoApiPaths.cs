namespace Middleware.Rentix.Interno.Business.Clients;

public static class RentixInternoApiPaths
{
    public const string V1 = "api/v1";

    public static class Catalogo
    {
        public const string Vehiculos = $"{V1}/interno/vehiculos";
        public const string Extras = $"{V1}/interno/extras";
        public const string MarcasVehiculo = $"{V1}/interno/marcas-vehiculo";
        public const string CategoriasVehiculo = $"{V1}/interno/categorias-vehiculo";
    }

    public static class Localizaciones
    {
        public const string Base = $"{V1}/interno/localizaciones";
        public const string Ciudades = $"{V1}/interno/ciudades";
        public const string Paises = $"{V1}/interno/paises";
    }

    public static class Clientes
    {
        public const string Base = $"{V1}/interno/clientes";
        public const string Conductores = $"{V1}/interno/conductores";
    }

    public static class Seguridad
    {
        public const string Usuarios = $"{V1}/interno/usuarios";
        public const string Roles = $"{V1}/interno/roles";
        public const string UsuariosRoles = $"{V1}/interno/usuarios-roles";
        public const string Auditorias = $"{V1}/interno/auditorias";
        public const string Auth = $"{V1}/auth";
    }

    public static class Reservas
    {
        public const string Base = $"{V1}/reservas";
        public const string Facturas = $"{V1}/facturas";
        public const string ReservasExtras = $"{V1}/reservas-extras";
        public const string ReservasConductores = $"{V1}/reservas-conductores";
    }
}
