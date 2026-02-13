-- CREAR LA BASE DE DATOS
CREATE DATABASE ReservaLaboratorios;
GO

-- USAR LA BASE DE DATOS
USE ReservaLaboratorios;
GO

-----------------------------------------------------
-- TABLA DOCENTE
CREATE TABLE docentes (
    id_docente INT IDENTITY(1,1) PRIMARY KEY,
    cedula VARCHAR(10) NOT NULL CHECK (LEN(cedula) = 10 AND cedula NOT LIKE '%[^0-9]%'),
    nombres VARCHAR(100) NOT NULL CHECK (nombres NOT LIKE '%[^a-zA-ZÁÉÍÓÚáéíóúÑñ ]%'),
    apellidos VARCHAR(100) NOT NULL CHECK (apellidos NOT LIKE '%[^a-zA-ZÁÉÍÓÚáéíóúÑñ ]%'),
    especialidad VARCHAR(100) NOT NULL CHECK (especialidad NOT LIKE '%[^a-zA-Z0-9ÁÉÍÓÚáéíóúÑñ ]%'),
    estado INT NOT NULL DEFAULT 1 CHECK (estado in (0,1)) -- activo/inactivo
);

-----------------------------------------------------
-- TABLA LABORATORIO
CREATE TABLE laboratorios (
    id_laboratorio INT IDENTITY(1,1) PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL CHECK (nombre NOT LIKE '%[^a-zA-Z0-9ÁÉÍÓÚáéíóúÑñ ]%'),
    capacidad_maxima INT NOT NULL CHECK (capacidad_maxima > 0),
    estado INT NOT NULL DEFAULT 1 CHECK (estado in (0,1)) -- activo/inactivo
);

-----------------------------------------------------
-- TABLA RESERVA
CREATE TABLE reservas (
    id_reserva INT IDENTITY(1,1) PRIMARY KEY,
    id_docente INT NOT NULL ,
    id_laboratorio INT NOT NULL,
    asunto VARCHAR(200) NOT NULL CHECK (asunto NOT LIKE '%[^a-zA-Z0-9ÁÉÍÓÚáéíóúÑñ ]%'),
    cantidad_estudiantes INT NOT NULL CHECK (cantidad_estudiantes > 0),
    fecha_reserva DATE NOT NULL,
    hora_inicio TIME NOT NULL,
    hora_fin TIME NOT NULL,
    estado INT NOT NULL DEFAULT 1 CHECK (estado in (1,2,3)), -- 1=Activa, 2=Cancelada, 3=Finalizada

    FOREIGN KEY (id_docente) REFERENCES docentes(id_docente),
    FOREIGN KEY (id_laboratorio) REFERENCES laboratorios(id_laboratorio)
);


-- eliminado de emergencia
DROP TABLE reservas;
DROP TABLE docentes;
DROP TABLE laboratorios;