-- Fase 1: tablas maestras — estado + borrado lógico (ejecutar una vez en la BD de la aplicación)

IF COL_LENGTH('dbo.PAIS', 'estado_pais') IS NULL
    ALTER TABLE dbo.PAIS ADD estado_pais CHAR(3) NOT NULL CONSTRAINT DF_PAIS_estado_pais DEFAULT ('ACT');
GO
IF COL_LENGTH('dbo.PAIS', 'es_eliminado') IS NULL
    ALTER TABLE dbo.PAIS ADD es_eliminado BIT NOT NULL CONSTRAINT DF_PAIS_es_eliminado DEFAULT (0);
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_PAIS_estado_pais')
    ALTER TABLE dbo.PAIS ADD CONSTRAINT CK_PAIS_estado_pais CHECK (estado_pais IN ('ACT','INA'));
GO

IF COL_LENGTH('dbo.CIUDADES', 'estado_ciudad') IS NULL
    ALTER TABLE dbo.CIUDADES ADD estado_ciudad CHAR(3) NOT NULL CONSTRAINT DF_CIUDADES_estado_ciudad DEFAULT ('ACT');
GO
IF COL_LENGTH('dbo.CIUDADES', 'es_eliminado') IS NULL
    ALTER TABLE dbo.CIUDADES ADD es_eliminado BIT NOT NULL CONSTRAINT DF_CIUDADES_es_eliminado DEFAULT (0);
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_CIUDADES_estado_ciudad')
    ALTER TABLE dbo.CIUDADES ADD CONSTRAINT CK_CIUDADES_estado_ciudad CHECK (estado_ciudad IN ('ACT','INA'));
GO

IF COL_LENGTH('dbo.MARCA_VEHICULOS', 'estado_marca') IS NULL
    ALTER TABLE dbo.MARCA_VEHICULOS ADD estado_marca CHAR(3) NOT NULL CONSTRAINT DF_MARCA_estado_marca DEFAULT ('ACT');
GO
IF COL_LENGTH('dbo.MARCA_VEHICULOS', 'es_eliminado') IS NULL
    ALTER TABLE dbo.MARCA_VEHICULOS ADD es_eliminado BIT NOT NULL CONSTRAINT DF_MARCA_es_eliminado DEFAULT (0);
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_MARCA_estado_marca')
    ALTER TABLE dbo.MARCA_VEHICULOS ADD CONSTRAINT CK_MARCA_estado_marca CHECK (estado_marca IN ('ACT','INA'));
GO

IF COL_LENGTH('dbo.CATEGORIA_VEHICULOS', 'estado_categoria') IS NULL
    ALTER TABLE dbo.CATEGORIA_VEHICULOS ADD estado_categoria CHAR(3) NOT NULL CONSTRAINT DF_CATEG_estado_categoria DEFAULT ('ACT');
GO
IF COL_LENGTH('dbo.CATEGORIA_VEHICULOS', 'es_eliminado') IS NULL
    ALTER TABLE dbo.CATEGORIA_VEHICULOS ADD es_eliminado BIT NOT NULL CONSTRAINT DF_CATEG_es_eliminado DEFAULT (0);
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_CATEG_estado_categoria')
    ALTER TABLE dbo.CATEGORIA_VEHICULOS ADD CONSTRAINT CK_CATEG_estado_categoria CHECK (estado_categoria IN ('ACT','INA'));
GO
