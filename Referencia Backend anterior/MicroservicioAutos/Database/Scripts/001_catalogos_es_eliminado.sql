-- Baja lógica en catálogos simples (alinear con EF: es_eliminado + HasQueryFilter).
-- Ejecutar en la base antes de usar POST .../inactivar en País, Ciudad, Marca y Categoría.

IF COL_LENGTH('PAIS', 'es_eliminado') IS NULL
BEGIN
    ALTER TABLE PAIS ADD es_eliminado BIT NOT NULL CONSTRAINT DF_PAIS_es_eliminado DEFAULT (0);
END
GO

IF COL_LENGTH('CIUDADES', 'es_eliminado') IS NULL
BEGIN
    ALTER TABLE CIUDADES ADD es_eliminado BIT NOT NULL CONSTRAINT DF_CIUDADES_es_eliminado DEFAULT (0);
END
GO

IF COL_LENGTH('MARCA_VEHICULOS', 'es_eliminado') IS NULL
BEGIN
    ALTER TABLE MARCA_VEHICULOS ADD es_eliminado BIT NOT NULL CONSTRAINT DF_MARCA_es_eliminado DEFAULT (0);
END
GO

IF COL_LENGTH('CATEGORIA_VEHICULOS', 'es_eliminado') IS NULL
BEGIN
    ALTER TABLE CATEGORIA_VEHICULOS ADD es_eliminado BIT NOT NULL CONSTRAINT DF_CATEGORIA_es_eliminado DEFAULT (0);
END
GO
