/*
  Agrega soporte de descripción para categoría de vehículo.
  Script idempotente para SQL Server.
*/
IF COL_LENGTH('CATEGORIA_VEHICULOS', 'descripcion_categoria') IS NULL
BEGIN
    ALTER TABLE CATEGORIA_VEHICULOS
    ADD descripcion_categoria NVARCHAR(250) NULL;
END
GO

