-- Vincula USUARIO_APP con cliente (ecommerce). Ejecutar en Azure SQL antes de usar POST /auth/register-cliente.

IF COL_LENGTH('dbo.USUARIO_APP', 'id_cliente') IS NULL
BEGIN
    ALTER TABLE dbo.USUARIO_APP ADD id_cliente INT NULL;
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_USUARIO_APP_CLIENTE'
)
BEGIN
    ALTER TABLE dbo.USUARIO_APP
    ADD CONSTRAINT FK_USUARIO_APP_CLIENTE
        FOREIGN KEY (id_cliente) REFERENCES dbo.cliente (id_cliente);
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes WHERE name = 'UQ_USUARIO_APP_ID_CLIENTE' AND object_id = OBJECT_ID('dbo.USUARIO_APP')
)
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX UQ_USUARIO_APP_ID_CLIENTE
    ON dbo.USUARIO_APP (id_cliente)
    WHERE id_cliente IS NOT NULL;
END
GO
