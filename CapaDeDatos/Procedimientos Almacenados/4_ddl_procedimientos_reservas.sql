-- 1. Obtener todas las reservas activas
CREATE OR ALTER PROCEDURE sp_listar_reservas
    @p_estado INT = NULL
AS
BEGIN
    SELECT 
        id_reserva,
        id_docente,
        id_laboratorio,
        asunto,
        cantidad_estudiantes,
        fecha_reserva,
        hora_inicio,
        hora_fin,
        estado
    FROM reservas
    WHERE
        (@p_estado IS NULL 
         OR estado = @p_estado)
END;
GO

-- 2. Registrar una nueva reserva de laboratorio
CREATE OR ALTER PROCEDURE sp_insertar_reserva
    @p_id_docente INT,
    @p_id_laboratorio INT,
    @p_asunto VARCHAR(200),
    @p_cantidad_estudiantes INT,
    @p_fecha_reserva DATE,
    @p_hora_inicio TIME,
    @p_hora_fin TIME
AS
BEGIN
    IF (CAST(@p_fecha_reserva AS DATETIME) + CAST(@p_hora_inicio AS DATETIME) <= SYSDATETIME())
        THROW 50001, 'La fecha y hora de la reserva no pueden ser pasadas', 1;

    INSERT INTO reservas (
        id_docente,
        id_laboratorio,
        asunto,
        cantidad_estudiantes,
        fecha_reserva,
        hora_inicio,
        hora_fin
    )
    VALUES (
        @p_id_docente,
        @p_id_laboratorio,
        @p_asunto,
        @p_cantidad_estudiantes,
        @p_fecha_reserva,
        @p_hora_inicio,
        @p_hora_fin
    );

    SELECT SCOPE_IDENTITY() AS id_generado;
END;
GO

-- 3. Actualizar los datos de una reserva existente
CREATE OR ALTER PROCEDURE sp_actualizar_reserva
    @p_id_reserva INT,
    @p_id_docente INT,
    @p_id_laboratorio INT,
    @p_asunto VARCHAR(200),
    @p_cantidad_estudiantes INT,
    @p_fecha_reserva DATE,
    @p_hora_inicio TIME,
    @p_hora_fin TIME,
    @p_estado INT  -- 1=Activa, 2=Cancelada, 3=Finalizada
AS
BEGIN
    UPDATE reservas
    SET id_docente = @p_id_docente,
        id_laboratorio = @p_id_laboratorio,
        asunto = @p_asunto,
        cantidad_estudiantes = @p_cantidad_estudiantes,
        fecha_reserva = @p_fecha_reserva,
        hora_inicio = @p_hora_inicio,
        hora_fin = @p_hora_fin,
        estado = @p_estado
    WHERE id_reserva = @p_id_reserva;
END;
GO


-- 4. Eliminar lógicamente una reserva
CREATE OR ALTER PROCEDURE sp_cambiar_estado_reserva
    @p_id_reserva INT,
    @p_estado INT
AS
BEGIN
    UPDATE reservas
    SET estado = @p_estado
    WHERE id_reserva = @p_id_reserva
    AND estado = 1;
END;
GO

-- 5. Busqueda por parametros opcionales
CREATE OR ALTER PROCEDURE sp_busqueda_parametrica_reservas
    @p_fecha_reserva_minima DATE = NULL,
    @p_fecha_reserva_maxima DATE = NULL,
    @p_id_docente INT = NULL,
    @p_id_laboratorio INT = NULL,
    @p_estado INT = NULL,
    @p_id_reserva_excluida INT = NULL
AS
BEGIN
    SELECT 
        id_reserva,
        id_docente,
        id_laboratorio,
        asunto,
        cantidad_estudiantes,
        fecha_reserva,
        hora_inicio,
        hora_fin,
        estado
    FROM reservas
    WHERE
        -- Filtro por fecha (opcional)
        (
            (@p_fecha_reserva_minima IS NULL AND @p_fecha_reserva_maxima IS NULL)
            OR
            (@p_fecha_reserva_minima IS NOT NULL AND @p_fecha_reserva_maxima IS NULL
                AND fecha_reserva = @p_fecha_reserva_minima)
            OR 
            (@p_fecha_reserva_minima IS NOT NULL AND @p_fecha_reserva_maxima IS NOT NULL
                AND fecha_reserva BETWEEN @p_fecha_reserva_minima AND @p_fecha_reserva_maxima)
        )

        -- Filtro por docente (opcional)
        AND (@p_id_docente IS NULL 
            OR id_docente = @p_id_docente)

        -- Filtro por laboratorio (opcional)
        AND (@p_id_laboratorio IS NULL 
            OR id_laboratorio = @p_id_laboratorio)

        AND (@p_estado IS NULL 
            OR estado = @p_estado)

        AND (@p_id_reserva_excluida IS NULL 
            OR id_reserva <> @p_id_reserva_excluida)
END;
GO

    
-- 6. filtar por rango de fechas
GO
CREATE OR ALTER PROCEDURE sp_listar_reservas_rango_fecha
    @p_fecha_minima DATE,
    @p_fecha_maxima DATE,
    @p_estado INT = NULL
AS
BEGIN
    SELECT 
        id_reserva,
        id_docente,
        id_laboratorio,
        asunto,
        cantidad_estudiantes,
        fecha_reserva,
        hora_inicio,
        hora_fin,
        estado
    FROM reservas
    WHERE
        fecha_reserva >= @p_fecha_minima
        AND
        fecha_reserva <= @p_fecha_maxima
        AND
        (@p_estado IS NULL 
         OR estado = @p_estado)
END;
GO

-- 7. BUscar por id
CREATE OR ALTER PROCEDURE sp_buscar_reserva
    @p_id_reserva INT
AS
BEGIN
    SELECT 
        id_reserva,
        id_docente,
        id_laboratorio,
        asunto,
        cantidad_estudiantes,
        fecha_reserva,
        hora_inicio,
        hora_fin,
        estado
    FROM reservas
    WHERE
        id_reserva = @p_id_reserva
END;
GO