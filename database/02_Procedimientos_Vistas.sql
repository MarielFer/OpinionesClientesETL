/* =====================================================================
   Sistema de Análisis de Opiniones de Clientes con Proceso ETL
   Práctica 2: Procedimientos almacenados y vistas
   Autor: Mariel Fernandez - 2022-1314
   Motor: SQL Server (SQLEXPRESS)

   IMPORTANTE: este script NO borra tablas ni datos.
   Usa CREATE OR ALTER, por lo que se puede ejecutar varias veces.
   Requiere que ya exista OpinionesClientesDB (script 01).

   Convención de los procedimientos de inserción:
     @Resultado =  1  -> registro insertado
     @Resultado =  0  -> registro duplicado (no se inserta)
     @Resultado = -1  -> referencia inexistente (cliente, producto, fuente...)
     @Motivo          -> texto que explica el resultado (NULL si se insertó)
   ===================================================================== */

USE OpinionesClientesDB;
GO

/* =====================  PROCEDIMIENTOS  ===================== */

/* ---- Fuentes de datos (fuente_datos.csv) ---- */
CREATE OR ALTER PROCEDURE dbo.usp_InsertarFuente
    @IdFuente   VARCHAR(10),
    @TipoFuente NVARCHAR(20),
    @FechaCarga DATE,
    @Resultado  INT OUTPUT,
    @Motivo     NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.FuenteDatos WHERE IdFuente = @IdFuente)
    BEGIN
        SET @Resultado = 0; SET @Motivo = N'Duplicado: ya existe el IdFuente ' + @IdFuente;
        RETURN;
    END

    INSERT INTO dbo.FuenteDatos (IdFuente, TipoFuente, FechaCarga)
    VALUES (@IdFuente, @TipoFuente, @FechaCarga);

    SET @Resultado = 1; SET @Motivo = NULL;
END
GO

/* ---- Clientes (clients.csv) ---- */
CREATE OR ALTER PROCEDURE dbo.usp_InsertarCliente
    @IdCliente INT,
    @Nombre    NVARCHAR(100),
    @Email     NVARCHAR(150),
    @Resultado INT OUTPUT,
    @Motivo    NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.Clientes WHERE IdCliente = @IdCliente)
    BEGIN
        SET @Resultado = 0; SET @Motivo = N'Duplicado: ya existe el IdCliente ' + CAST(@IdCliente AS NVARCHAR(20));
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.Clientes WHERE Email = @Email)
    BEGIN
        SET @Resultado = 0; SET @Motivo = N'Duplicado: el email ya está registrado (' + @Email + N')';
        RETURN;
    END

    INSERT INTO dbo.Clientes (IdCliente, Nombre, Email)
    VALUES (@IdCliente, @Nombre, @Email);

    SET @Resultado = 1; SET @Motivo = NULL;
END
GO

/* ---- Productos (products.csv). Crea la categoría si todavía no existe ---- */
CREATE OR ALTER PROCEDURE dbo.usp_InsertarProducto
    @IdProducto      INT,
    @Nombre          NVARCHAR(100),
    @NombreCategoria NVARCHAR(50),
    @Resultado       INT OUTPUT,
    @Motivo          NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @IdCategoria INT;

    IF EXISTS (SELECT 1 FROM dbo.Productos WHERE IdProducto = @IdProducto)
    BEGIN
        SET @Resultado = 0; SET @Motivo = N'Duplicado: ya existe el IdProducto ' + CAST(@IdProducto AS NVARCHAR(20));
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.Productos WHERE Nombre = @Nombre)
    BEGIN
        SET @Resultado = 0; SET @Motivo = N'Duplicado: ya existe un producto con el nombre ' + @Nombre;
        RETURN;
    END

    SELECT @IdCategoria = IdCategoria FROM dbo.Categorias WHERE Nombre = @NombreCategoria;

    IF @IdCategoria IS NULL
    BEGIN
        INSERT INTO dbo.Categorias (Nombre) VALUES (@NombreCategoria);
        SET @IdCategoria = SCOPE_IDENTITY();
    END

    INSERT INTO dbo.Productos (IdProducto, Nombre, IdCategoria)
    VALUES (@IdProducto, @Nombre, @IdCategoria);

    SET @Resultado = 1; SET @Motivo = NULL;
END
GO

/* ---- Opiniones / encuestas internas (surveys_part1.csv) ---- */
CREATE OR ALTER PROCEDURE dbo.usp_InsertarOpinion
    @IdOpinion           INT,
    @IdCliente           INT,
    @IdProducto          INT,
    @IdFuente            VARCHAR(10),
    @Fecha               DATE,
    @Comentario          NVARCHAR(300),
    @IdClasificacion     TINYINT,
    @PuntajeSatisfaccion TINYINT,
    @Resultado           INT OUTPUT,
    @Motivo              NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.Opiniones WHERE IdOpinion = @IdOpinion)
    BEGIN
        SET @Resultado = 0; SET @Motivo = N'Duplicado: ya existe el IdOpinion ' + CAST(@IdOpinion AS NVARCHAR(20));
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.Clientes WHERE IdCliente = @IdCliente)
    BEGIN
        SET @Resultado = -1; SET @Motivo = N'Integridad referencial: el cliente ' + CAST(@IdCliente AS NVARCHAR(20)) + N' no existe';
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.Productos WHERE IdProducto = @IdProducto)
    BEGIN
        SET @Resultado = -1; SET @Motivo = N'Integridad referencial: el producto ' + CAST(@IdProducto AS NVARCHAR(20)) + N' no existe';
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.FuenteDatos WHERE IdFuente = @IdFuente)
    BEGIN
        SET @Resultado = -1; SET @Motivo = N'Integridad referencial: la fuente ' + @IdFuente + N' no existe';
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.Clasificaciones WHERE IdClasificacion = @IdClasificacion)
    BEGIN
        SET @Resultado = -1; SET @Motivo = N'Integridad referencial: la clasificación ' + CAST(@IdClasificacion AS NVARCHAR(10)) + N' no existe';
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.Opiniones
               WHERE IdCliente = @IdCliente AND IdProducto = @IdProducto
                 AND Fecha = @Fecha AND Comentario = @Comentario)
    BEGIN
        SET @Resultado = 0; SET @Motivo = N'Duplicado: misma opinión (cliente, producto, fecha y comentario)';
        RETURN;
    END

    INSERT INTO dbo.Opiniones
        (IdOpinion, IdCliente, IdProducto, IdFuente, Fecha, Comentario, IdClasificacion, PuntajeSatisfaccion)
    VALUES
        (@IdOpinion, @IdCliente, @IdProducto, @IdFuente, @Fecha, @Comentario, @IdClasificacion, @PuntajeSatisfaccion);

    SET @Resultado = 1; SET @Motivo = NULL;
END
GO

/* ---- Comentarios sociales (social_comments.csv). IdCliente puede ser NULL ---- */
CREATE OR ALTER PROCEDURE dbo.usp_InsertarComentarioSocial
    @IdComentario    VARCHAR(10),
    @IdCliente       INT = NULL,
    @IdProducto      INT,
    @IdFuente        VARCHAR(10),
    @Plataforma      NVARCHAR(30),
    @Fecha           DATE,
    @Comentario      NVARCHAR(300),
    @IdClasificacion TINYINT,
    @Resultado       INT OUTPUT,
    @Motivo          NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.ComentariosSociales WHERE IdComentario = @IdComentario)
    BEGIN
        SET @Resultado = 0; SET @Motivo = N'Duplicado: ya existe el IdComentario ' + @IdComentario;
        RETURN;
    END

    IF @IdCliente IS NOT NULL
       AND NOT EXISTS (SELECT 1 FROM dbo.Clientes WHERE IdCliente = @IdCliente)
    BEGIN
        SET @Resultado = -1; SET @Motivo = N'Integridad referencial: el cliente ' + CAST(@IdCliente AS NVARCHAR(20)) + N' no existe';
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.Productos WHERE IdProducto = @IdProducto)
    BEGIN
        SET @Resultado = -1; SET @Motivo = N'Integridad referencial: el producto ' + CAST(@IdProducto AS NVARCHAR(20)) + N' no existe';
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.FuenteDatos WHERE IdFuente = @IdFuente)
    BEGIN
        SET @Resultado = -1; SET @Motivo = N'Integridad referencial: la fuente ' + @IdFuente + N' no existe';
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.Clasificaciones WHERE IdClasificacion = @IdClasificacion)
    BEGIN
        SET @Resultado = -1; SET @Motivo = N'Integridad referencial: la clasificación ' + CAST(@IdClasificacion AS NVARCHAR(10)) + N' no existe';
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.ComentariosSociales
               WHERE (IdCliente = @IdCliente OR (IdCliente IS NULL AND @IdCliente IS NULL))
                 AND IdProducto = @IdProducto AND Plataforma = @Plataforma
                 AND Fecha = @Fecha AND Comentario = @Comentario)
    BEGIN
        SET @Resultado = 0; SET @Motivo = N'Duplicado: mismo comentario social (cliente, producto, plataforma, fecha y texto)';
        RETURN;
    END

    INSERT INTO dbo.ComentariosSociales
        (IdComentario, IdCliente, IdProducto, IdFuente, Plataforma, Fecha, Comentario, IdClasificacion)
    VALUES
        (@IdComentario, @IdCliente, @IdProducto, @IdFuente, @Plataforma, @Fecha, @Comentario, @IdClasificacion);

    SET @Resultado = 1; SET @Motivo = NULL;
END
GO

/* ---- Reseñas web (web_reviews.csv) ---- */
CREATE OR ALTER PROCEDURE dbo.usp_InsertarResenaWeb
    @IdResena        VARCHAR(10),
    @IdCliente       INT,
    @IdProducto      INT,
    @IdFuente        VARCHAR(10),
    @Fecha           DATE,
    @Comentario      NVARCHAR(300),
    @Rating          TINYINT,
    @IdClasificacion TINYINT,
    @Resultado       INT OUTPUT,
    @Motivo          NVARCHAR(300) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.ResenasWeb WHERE IdResena = @IdResena)
    BEGIN
        SET @Resultado = 0; SET @Motivo = N'Duplicado: ya existe el IdResena ' + @IdResena;
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.Clientes WHERE IdCliente = @IdCliente)
    BEGIN
        SET @Resultado = -1; SET @Motivo = N'Integridad referencial: el cliente ' + CAST(@IdCliente AS NVARCHAR(20)) + N' no existe';
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.Productos WHERE IdProducto = @IdProducto)
    BEGIN
        SET @Resultado = -1; SET @Motivo = N'Integridad referencial: el producto ' + CAST(@IdProducto AS NVARCHAR(20)) + N' no existe';
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.FuenteDatos WHERE IdFuente = @IdFuente)
    BEGIN
        SET @Resultado = -1; SET @Motivo = N'Integridad referencial: la fuente ' + @IdFuente + N' no existe';
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.Clasificaciones WHERE IdClasificacion = @IdClasificacion)
    BEGIN
        SET @Resultado = -1; SET @Motivo = N'Integridad referencial: la clasificación ' + CAST(@IdClasificacion AS NVARCHAR(10)) + N' no existe';
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.ResenasWeb
               WHERE IdCliente = @IdCliente AND IdProducto = @IdProducto
                 AND Fecha = @Fecha AND Comentario = @Comentario)
    BEGIN
        SET @Resultado = 0; SET @Motivo = N'Duplicado: misma reseña (cliente, producto, fecha y comentario)';
        RETURN;
    END

    INSERT INTO dbo.ResenasWeb
        (IdResena, IdCliente, IdProducto, IdFuente, Fecha, Comentario, Rating, IdClasificacion)
    VALUES
        (@IdResena, @IdCliente, @IdProducto, @IdFuente, @Fecha, @Comentario, @Rating, @IdClasificacion);

    SET @Resultado = 1; SET @Motivo = NULL;
END
GO

/* ---- Registro de rechazos. No repite una fila ya registrada (carga repetible) ---- */
CREATE OR ALTER PROCEDURE dbo.usp_RegistrarRechazo
    @ArchivoOrigen NVARCHAR(100),
    @NumeroFila    INT,
    @Motivo        NVARCHAR(300),
    @DatoOriginal  NVARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.RegistrosRechazados
               WHERE ArchivoOrigen = @ArchivoOrigen
                 AND NumeroFila    = @NumeroFila
                 AND Motivo        = @Motivo)
        RETURN;

    INSERT INTO dbo.RegistrosRechazados (ArchivoOrigen, NumeroFila, Motivo, DatoOriginal)
    VALUES (@ArchivoOrigen, @NumeroFila, @Motivo, @DatoOriginal);
END
GO

/* ---- Devuelve la primera fuente de un tipo (Web, Red Social o CSV) ---- */
CREATE OR ALTER PROCEDURE dbo.usp_ObtenerFuentePorTipo
    @TipoFuente NVARCHAR(20),
    @IdFuente   VARCHAR(10) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (1) @IdFuente = IdFuente
    FROM dbo.FuenteDatos
    WHERE TipoFuente = @TipoFuente
    ORDER BY IdFuente;
END
GO

/* =====================  VISTAS  ===================== */

/* Las tres fuentes de opinión en un solo resultado */
CREATE OR ALTER VIEW dbo.vw_TodasLasOpiniones
AS
SELECT  N'Encuesta interna'      AS Origen,
        CAST(o.IdOpinion AS VARCHAR(10)) AS IdRegistro,
        o.IdCliente, o.IdProducto, o.IdFuente, o.Fecha, o.Comentario,
        c.Nombre                 AS Clasificacion,
        o.PuntajeSatisfaccion    AS Puntaje
FROM dbo.Opiniones o
JOIN dbo.Clasificaciones c ON c.IdClasificacion = o.IdClasificacion
UNION ALL
SELECT  N'Red social: ' + s.Plataforma,
        s.IdComentario,
        s.IdCliente, s.IdProducto, s.IdFuente, s.Fecha, s.Comentario,
        c.Nombre,
        NULL
FROM dbo.ComentariosSociales s
JOIN dbo.Clasificaciones c ON c.IdClasificacion = s.IdClasificacion
UNION ALL
SELECT  N'Reseña web',
        w.IdResena,
        w.IdCliente, w.IdProducto, w.IdFuente, w.Fecha, w.Comentario,
        c.Nombre,
        w.Rating
FROM dbo.ResenasWeb w
JOIN dbo.Clasificaciones c ON c.IdClasificacion = w.IdClasificacion;
GO

/* Cantidad de opiniones por producto y clasificación */
CREATE OR ALTER VIEW dbo.vw_OpinionesPorProducto
AS
SELECT  p.IdProducto,
        p.Nombre        AS Producto,
        cat.Nombre      AS Categoria,
        v.Clasificacion,
        COUNT(*)        AS TotalOpiniones
FROM dbo.vw_TodasLasOpiniones v
JOIN dbo.Productos  p   ON p.IdProducto  = v.IdProducto
JOIN dbo.Categorias cat ON cat.IdCategoria = p.IdCategoria
GROUP BY p.IdProducto, p.Nombre, cat.Nombre, v.Clasificacion;
GO

/* Rechazos agrupados por archivo y motivo */
CREATE OR ALTER VIEW dbo.vw_ResumenRechazos
AS
SELECT  ArchivoOrigen,
        Motivo,
        COUNT(*)          AS Cantidad,
        MAX(FechaRechazo) AS UltimoRechazo
FROM dbo.RegistrosRechazados
GROUP BY ArchivoOrigen, Motivo;
GO

/* Filas actuales de cada tabla (para comprobar la carga) */
CREATE OR ALTER VIEW dbo.vw_ResumenCarga
AS
SELECT N'Categorias'          AS Tabla, COUNT(*) AS Filas FROM dbo.Categorias
UNION ALL SELECT N'Clasificaciones',      COUNT(*) FROM dbo.Clasificaciones
UNION ALL SELECT N'FuenteDatos',          COUNT(*) FROM dbo.FuenteDatos
UNION ALL SELECT N'Clientes',             COUNT(*) FROM dbo.Clientes
UNION ALL SELECT N'Productos',            COUNT(*) FROM dbo.Productos
UNION ALL SELECT N'Opiniones',            COUNT(*) FROM dbo.Opiniones
UNION ALL SELECT N'ComentariosSociales',  COUNT(*) FROM dbo.ComentariosSociales
UNION ALL SELECT N'ResenasWeb',           COUNT(*) FROM dbo.ResenasWeb
UNION ALL SELECT N'RegistrosRechazados',  COUNT(*) FROM dbo.RegistrosRechazados;
GO

/* =====================  COMPROBACIÓN  ===================== */
SELECT name AS Procedimiento FROM sys.procedures WHERE name LIKE 'usp[_]%' ORDER BY name;
SELECT name AS Vista         FROM sys.views      WHERE name LIKE 'vw[_]%'  ORDER BY name;
GO