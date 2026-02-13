-- 1. Obtener todos
CREATE OR ALTER PROCEDURE sp_listar_laboratorios
    @p_estado INT = NULL
AS
BEGIN
    SELECT 
        id_laboratorio, 
        nombre, 
        capacidad_maxima, 
        estado
    FROM laboratorios
    WHERE
        (@p_estado IS NULL 
         OR estado = @p_estado)
END;
GO


-- 2. Insertar un nuevo laboratorio 
CREATE OR ALTER PROCEDURE sp_insertar_laboratorio
    @p_nombre VARCHAR(100),
    @p_capacidad_maxima INT
AS
BEGIN
    INSERT INTO laboratorios (nombre, capacidad_maxima)
    VALUES (@p_nombre, @p_capacidad_maxima);

    -- Retorna el ID generado automáticamente
    SELECT SCOPE_IDENTITY() AS id_generado;
END;
GO


-- 3. Actualizar los datos de un laboratorio
CREATE OR ALTER PROCEDURE sp_actualizar_laboratorio
    @p_id_laboratorio INT,
    @p_nombre VARCHAR(100),
    @p_capacidad_maxima INT,
    @p_estado INT
AS
BEGIN
    UPDATE laboratorios
    SET nombre = @p_nombre,
        capacidad_maxima = @p_capacidad_maxima,
        estado = @p_estado
    WHERE id_laboratorio = @p_id_laboratorio;
END;
GO


-- 4. Eliminar logicamente un laboratorio 
CREATE OR ALTER PROCEDURE sp_cambiar_estado_laboratorio
    @p_id_laboratorio INT,
    @p_estado INT
AS
BEGIN
    UPDATE laboratorios
    SET estado = @p_estado
    WHERE id_laboratorio = @p_id_laboratorio;
END;
GO


-- 7. BUscar por id
CREATE OR ALTER PROCEDURE sp_buscar_laboratorio
    @p_id_laboratorio INT
AS
BEGIN
    SELECT 
        id_laboratorio, 
        nombre, 
        capacidad_maxima, 
        estado
    FROM laboratorios
    WHERE
        id_laboratorio = @p_id_laboratorio
END;
GO