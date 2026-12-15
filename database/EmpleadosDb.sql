/*
  Sistema de Registro de Empleados
  Crea la base de datos EmpleadosDb, la tabla Empleados e inserta 3 registros de prueba.
  Se puede ejecutar en un servidor vacío o sobre una base ya creada con las migraciones de EF Core.
  Motor: SQL Server 2019 o superior.
*/

IF DB_ID(N'EmpleadosDb') IS NULL
    CREATE DATABASE EmpleadosDb;
GO

USE EmpleadosDb;
GO

IF OBJECT_ID(N'dbo.Empleados', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Empleados
    (
        Id           INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Empleados PRIMARY KEY,
        Nombre       NVARCHAR(120)      NOT NULL,
        Telefono     NVARCHAR(20)       NOT NULL,
        Puesto       NVARCHAR(80)       NOT NULL,
        FechaIngreso DATE               NOT NULL
    );
END
GO

INSERT INTO dbo.Empleados (Nombre, Telefono, Puesto, FechaIngreso)
VALUES
    (N'Ana Sofía López Martínez', N'6691234567', N'Contadora general',            '2022-07-01'),
    (N'Carlos Ramírez Soto',      N'6697654321', N'Desarrollador Web Jr',         '2024-01-08'),
    (N'María Fernanda Ruiz Peña', N'6699876543', N'Gerente de Recursos Humanos',  '2023-03-15');
GO

SELECT Id, Nombre, Telefono, Puesto, FechaIngreso
FROM dbo.Empleados
ORDER BY Id;
GO
