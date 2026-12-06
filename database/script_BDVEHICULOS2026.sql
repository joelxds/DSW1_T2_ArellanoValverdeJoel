USE master;
GO

CREATE DATABASE BDVEHICULOS2026;
GO

USE BDVEHICULOS2026;
GO

CREATE TABLE dbo.Vehiculos
(
    Id     INT IDENTITY(1,1) PRIMARY KEY,
    Placa  VARCHAR(10) NOT NULL,
    Marca  VARCHAR(60) NOT NULL,
    Modelo VARCHAR(60) NOT NULL,
    Anio   INT NOT NULL,
    Precio DECIMAL(10,2) NOT NULL,
    Estado VARCHAR(20) NOT NULL
);
GO

CREATE PROCEDURE dbo.usp_ListarVehiculos
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Placa, Marca, Modelo, Anio, Precio, Estado
    FROM dbo.Vehiculos
    ORDER BY Id;
END
GO

CREATE PROCEDURE dbo.usp_RegistrarVehiculo
    @Placa  VARCHAR(10),
    @Marca  VARCHAR(60),
    @Modelo VARCHAR(60),
    @Anio   INT,
    @Precio DECIMAL(10,2),
    @Estado VARCHAR(20)
AS
BEGIN
    INSERT INTO dbo.Vehiculos (Placa, Marca, Modelo, Anio, Precio, Estado)
    VALUES (@Placa, @Marca, @Modelo, @Anio, @Precio, @Estado);
END
GO

CREATE PROCEDURE dbo.usp_ActualizarVehiculo
    @Id     INT,
    @Placa  VARCHAR(10),
    @Marca  VARCHAR(60),
    @Modelo VARCHAR(60),
    @Anio   INT,
    @Precio DECIMAL(10,2),
    @Estado VARCHAR(20)
AS
BEGIN
    UPDATE dbo.Vehiculos
    SET Placa  = @Placa,
        Marca  = @Marca,
        Modelo = @Modelo,
        Anio   = @Anio,
        Precio = @Precio,
        Estado = @Estado
    WHERE Id = @Id;
END
GO

CREATE PROCEDURE dbo.usp_EliminarVehiculo
    @Id INT
AS
BEGIN
    DELETE FROM dbo.Vehiculos WHERE Id = @Id;
END
GO

CREATE PROCEDURE dbo.usp_ObtenerVehiculo
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Placa, Marca, Modelo, Anio, Precio, Estado
    FROM dbo.Vehiculos
    WHERE Id = @Id;
END
GO

CREATE PROCEDURE dbo.usp_BuscarVehiculos
    @Marca  VARCHAR(60),
    @Modelo VARCHAR(60)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Placa, Marca, Modelo, Anio, Precio, Estado
    FROM dbo.Vehiculos
    WHERE Marca LIKE '%' + ISNULL(@Marca, '') + '%'
      AND Modelo LIKE '%' + ISNULL(@Modelo, '') + '%'
    ORDER BY Marca, Modelo;
END
GO

CREATE PROCEDURE dbo.usp_ReservarVehiculo
    @Id INT
AS
BEGIN
    UPDATE dbo.Vehiculos
    SET Estado = 'Reservado'
    WHERE Id = @Id AND Estado = 'Disponible';
END
GO

CREATE PROCEDURE dbo.usp_FinalizarReservaVehiculo
    @Id INT
AS
BEGIN
    UPDATE dbo.Vehiculos
    SET Estado = 'Disponible'
    WHERE Id = @Id AND Estado = 'Reservado';
END
GO

INSERT INTO dbo.Vehiculos (Placa, Marca, Modelo, Anio, Precio, Estado) VALUES
('ABC-123', 'Toyota', 'Corolla', 2022, 18500.00, 'Disponible'),
('DEF-456', 'Hyundai', 'Tucson', 2023, 24000.00, 'Disponible'),
('GHI-789', 'Kia', 'Rio', 2021, 13500.00, 'Mantenimiento');
GO
