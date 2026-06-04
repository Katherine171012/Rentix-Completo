-- Migración opcional: alinear columnas UTC a timestamptz (si aún están como timestamp without time zone).
-- Ejecutar solo si information_schema confirma timestamp without time zone.

ALTER TABLE public.rol
    ALTER COLUMN fecha_registro_utc TYPE timestamptz USING fecha_registro_utc AT TIME ZONE 'UTC',
    ALTER COLUMN fecha_modificacion_utc TYPE timestamptz USING fecha_modificacion_utc AT TIME ZONE 'UTC';

ALTER TABLE public.usuario_app
    ALTER COLUMN fecha_registro_utc TYPE timestamptz USING fecha_registro_utc AT TIME ZONE 'UTC',
    ALTER COLUMN fecha_modificacion_utc TYPE timestamptz USING fecha_modificacion_utc AT TIME ZONE 'UTC';

ALTER TABLE public.usuarios_roles
    ALTER COLUMN fecha_registro_utc TYPE timestamptz USING fecha_registro_utc AT TIME ZONE 'UTC',
    ALTER COLUMN fecha_modificacion_utc TYPE timestamptz USING fecha_modificacion_utc AT TIME ZONE 'UTC';

ALTER TABLE public.auditoria
    ALTER COLUMN fecha_evento_utc TYPE timestamptz USING fecha_evento_utc AT TIME ZONE 'UTC';
