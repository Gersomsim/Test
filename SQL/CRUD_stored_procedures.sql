CREATE PROCEDURE SP_CreateDato
    @pais BIGINT,
    @canal BIGINT,
    @promocion BIGINT,
    @cliente NVARCHAR(255),
    @periodo INT,
    @plazos NVARCHAR(MAX),
    @productos NVARCHAR(MAX),
    @sucursales NVARCHAR(MAX)

AS
BEGIN
    INSERT INTO datos (pais, canal, promocion, cliente, periodo, plazos, productos, sucursales)
    VALUES (@pais, @canal, @promocion, @cliente, @periodo, @plazos, @productos, @sucursales);
END;

CREATE PROCEDURE SP_GetAllDatos
AS
BEGIN
    SELECT * FROM datos;
END;

CREATE PROCEDURE SP_GetByIdDato(
    @datoid INT
)
AS
BEGIN
    SELECT * FROM datos WHERE datoid = @datoid;
END;

CREATE PROCEDURE SP_UpdateDato(
    @datoid INT,
    @pais BIGINT,
    @canal BIGINT,
    @promocion BIGINT,
    @cliente NVARCHAR(255),
    @familia NVARCHAR(255),
    @periodo INT,
    @plazos NVARCHAR(MAX),
    @productos NVARCHAR(MAX),
    @sucursales NVARCHAR(MAX)
)
AS
BEGIN
    UPDATE datos
    SET pais = @pais,
        canal = @canal,
        promocion = @promocion,
        cliente = @cliente,
        familia = @familia,
        periodo = @periodo,
        plazos = @plazos,
        productos = @productos,
        sucursales = @sucursales
    WHERE datoid = @datoid;
END;

CREATE PROCEDURE SP_DeleteDato(
    @datoid INT
)
AS
BEGIN
    DELETE FROM datos WHERE datoid = @datoid;
END;

CREATE PROCEDURE SP_CRUDDatos(
    @Operacion NVARCHAR(10),
    @datoId INT = NULL,
    @pais BIGINT = NULL,
    @canal BIGINT = NULL,
    @promocion BIGINT = NULL,
    @cliente NVARCHAR(255) = NULL,
    @familia NVARCHAR(255) = NULL,
    @periodo INT = NULL,
    @plazos NVARCHAR(MAX) = NULL,
    @productos NVARCHAR(MAX) = NULL,
    @sucursales NVARCHAR(MAX) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;
    
    IF @Operacion = 'CREATE'
        EXEC SP_CreateDato @pais, @canal, @promocion, @cliente, @familia, @periodo, @plazos, @productos, @sucursales;
    ELSE IF @Operacion = 'READ'
        IF @datoId IS NULL
            EXEC SP_GetAllDatos;
        ELSE
            EXEC SP_GetByIdDato @datoId;
    ELSE IF @Operacion = 'UPDATE'
        EXEC SP_UpdateDato @datoId, @pais, @canal, @promocion, @cliente, @familia, @periodo, @plazos, @productos, @sucursales;
    ELSE IF @Operacion = 'DELETE'
        EXEC SP_DeleteDato @datoId;
END
