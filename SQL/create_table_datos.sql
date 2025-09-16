CREATE DATABASE grupo_salinas;
USE grupo_salinas;


CREATE TABLE datos (
  datoId INT IDENTITY(1,1) PRIMARY KEY,
  pais BIGINT,
  canal BIGINT,
  promocion BIGINT,
  cliente NVARCHAR(255),
  familia NVARCHAR(255),
  periodo INT,
  plazos NVARCHAR(MAX),
  productos NVARCHAR(MAX),
  sucursales NVARCHAR(MAX)
);