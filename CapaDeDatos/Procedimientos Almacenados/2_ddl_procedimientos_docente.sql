-----------------------------------------------------
-- CRUD DE TABLA DOCENTE
-----------------------------------------------------
-- 1. Listar
CREATE OR ALTER PROCEDURE sp_listar_docentes
    @p_estado INT = NULL
AS
BEGIN
    SELECT 
        id_docente, 
        cedula, 
        nombres,    
        apellidos, 
        especialidad, 
        estado
    FROM docentes
    WHERE 
        (@p_estado IS NULL 
         OR estado = @p_estado)
END;

GO
-- 2. Insertar
CREATE OR ALTER PROCEDURE sp_insertar_docente
    @p_cedula VARCHAR(10),
    @p_nombres VARCHAR(100),
    @p_apellidos VARCHAR(100),
    @p_especialidad VARCHAR(100)
AS
BEGIN
    INSERT INTO docentes (cedula, nombres, apellidos, especialidad)
    VALUES (@p_cedula, @p_nombres, @p_apellidos, @p_especialidad);

    -- Retorna el ID generado
    SELECT SCOPE_IDENTITY() AS id_generado;
END;
GO


-- 3. Actualizar
CREATE OR ALTER PROCEDURE sp_actualizar_docente
    @p_id_docente INT,
    @p_cedula VARCHAR(10),
    @p_nombres VARCHAR(100),
    @p_apellidos VARCHAR(100),
    @p_especialidad VARCHAR(100),
    @p_estado INT
AS
BEGIN
    IF EXISTS (SELECT 1 FROM docentes WHERE cedula = @p_cedula AND id_docente <> @p_id_docente)
        THROW 50001, 'El numero de cedula al que intentas actualizar ya se encuentra en uso', 1;

    UPDATE docentes
    SET cedula = @p_cedula,
        nombres = @p_nombres,
        apellidos = @p_apellidos,
        especialidad = @p_especialidad,
        estado = @p_estado
    WHERE id_docente = @p_id_docente;
END;
GO

-- 4. Eliminar
CREATE OR ALTER PROCEDURE sp_cambiar_estado_docente
    @p_id_docente INT,
    @p_estado INT
AS
BEGIN
    UPDATE docentes
    SET estado = @p_estado
    WHERE id_docente = @p_id_docente;
END;
GO



-- 7. BUscar por cedula
CREATE OR ALTER PROCEDURE sp_buscar_docente_por_cedula
    @p_cedula VARCHAR(10)
AS
BEGIN
    SELECT 
        id_docente, 
        cedula, 
        nombres,    
        apellidos, 
        especialidad, 
        estado
    FROM docentes
    WHERE
        cedula = @p_cedula
END;
GO

-- 7. BUscar por cedula
CREATE OR ALTER PROCEDURE sp_buscar_docente_por_id
    @p_id_docente INT
AS
BEGIN
    SELECT 
        id_docente, 
        cedula, 
        nombres,    
        apellidos, 
        especialidad, 
        estado
    FROM docentes
    WHERE
         id_docente = @p_id_docente
END;
GO