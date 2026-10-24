/* =====================================================================
   Sistema de Análisis de Opiniones de Clientes con Proceso ETL
   Práctica 1: Creación y modelado de la base de datos transaccional
   Motor: SQL Server
   Basado en los CSV: clients, products, fuente_datos,
                      surveys_part1, social_comments, web_reviews
   ===================================================================== */

IF DB_ID('OpinionesClientesDB') IS NULL
    CREATE DATABASE OpinionesClientesDB;
GO

USE OpinionesClientesDB;
GO


/* =====================  CATÁLOGOS Y MAESTROS  ===================== */

/* Categorías (normalizadas desde products.csv -> Categoría) */
CREATE TABLE dbo.Categorias (
    IdCategoria INT IDENTITY(1,1) NOT NULL,
    Nombre      NVARCHAR(50)      NOT NULL,
    CONSTRAINT PK_Categorias        PRIMARY KEY (IdCategoria),
    CONSTRAINT UQ_Categorias_Nombre UNIQUE (Nombre)
);
GO

/* Clasificación de la opinión (Positiva / Negativa / Neutra) */
CREATE TABLE dbo.Clasificaciones (
    IdClasificacion TINYINT     NOT NULL,
    Nombre          NVARCHAR(20) NOT NULL,
    CONSTRAINT PK_Clasificaciones        PRIMARY KEY (IdClasificacion),
    CONSTRAINT UQ_Clasificaciones_Nombre UNIQUE (Nombre)
);
GO

INSERT INTO dbo.Clasificaciones (IdClasificacion, Nombre)
VALUES (1, N'Positiva'), (2, N'Negativa'), (3, N'Neutra');
GO

/* fuente_datos.csv  (IdFuente = F001..F100) */
CREATE TABLE dbo.FuenteDatos (
    IdFuente   VARCHAR(10)  NOT NULL,          -- F001, F002, ...
    TipoFuente NVARCHAR(20) NOT NULL,          -- Web | Red Social | CSV
    FechaCarga DATE         NOT NULL,
    CONSTRAINT PK_FuenteDatos PRIMARY KEY (IdFuente),
    CONSTRAINT CK_FuenteDatos_Tipo CHECK (TipoFuente IN (N'Web', N'Red Social', N'CSV'))
);
GO

/* clients.csv */
CREATE TABLE dbo.Clientes (
    IdCliente INT           NOT NULL,          -- viene del CSV (1..500)
    Nombre    NVARCHAR(100) NOT NULL,
    Email     NVARCHAR(150) NOT NULL,
    CONSTRAINT PK_Clientes       PRIMARY KEY (IdCliente),
    CONSTRAINT UQ_Clientes_Email UNIQUE (Email),
    CONSTRAINT CK_Clientes_Email CHECK (Email LIKE N'%_@_%._%')
);
GO

/* products.csv */
CREATE TABLE dbo.Productos (
    IdProducto  INT           NOT NULL,        -- viene del CSV (1..200)
    Nombre      NVARCHAR(100) NOT NULL,
    IdCategoria INT           NOT NULL,
    CONSTRAINT PK_Productos        PRIMARY KEY (IdProducto),
    CONSTRAINT UQ_Productos_Nombre UNIQUE (Nombre),
    CONSTRAINT FK_Productos_Categorias FOREIGN KEY (IdCategoria)
        REFERENCES dbo.Categorias (IdCategoria)
);
GO

/* =====================  TABLAS DE OPINIÓN (una por fuente)  ===================== */

/* surveys_part1.csv  -> encuestas internas (IdOpinion, Clasificación, PuntajeSatisfacción) */
CREATE TABLE dbo.Opiniones (
    IdOpinion           INT           NOT NULL,   -- viene del CSV
    IdCliente           INT           NOT NULL,
    IdProducto          INT           NOT NULL,
    IdFuente            VARCHAR(10)   NOT NULL,   -- fuente de tipo 'CSV'
    Fecha               DATE          NOT NULL,
    Comentario          NVARCHAR(300) NOT NULL,
    IdClasificacion     TINYINT       NOT NULL,
    PuntajeSatisfaccion TINYINT       NOT NULL,   -- escala 1 a 5
    CONSTRAINT PK_Opiniones PRIMARY KEY (IdOpinion),
    CONSTRAINT FK_Opiniones_Clientes        FOREIGN KEY (IdCliente)       REFERENCES dbo.Clientes (IdCliente),
    CONSTRAINT FK_Opiniones_Productos       FOREIGN KEY (IdProducto)      REFERENCES dbo.Productos (IdProducto),
    CONSTRAINT FK_Opiniones_FuenteDatos     FOREIGN KEY (IdFuente)        REFERENCES dbo.FuenteDatos (IdFuente),
    CONSTRAINT FK_Opiniones_Clasificaciones FOREIGN KEY (IdClasificacion) REFERENCES dbo.Clasificaciones (IdClasificacion),
    CONSTRAINT CK_Opiniones_Puntaje    CHECK (PuntajeSatisfaccion BETWEEN 1 AND 5),
    CONSTRAINT CK_Opiniones_Comentario CHECK (LEN(LTRIM(RTRIM(Comentario))) > 0),
    CONSTRAINT UQ_Opiniones_Duplicado  UNIQUE (IdCliente, IdProducto, Fecha, Comentario)
);
GO

/* social_comments.csv -> IdCliente puede venir vacío (88 de 200 filas) */
CREATE TABLE dbo.ComentariosSociales (
    IdComentario    VARCHAR(10)   NOT NULL,       -- T0001, T0002, ...
    IdCliente       INT           NULL,           -- NULL = usuario no identificado
    IdProducto      INT           NOT NULL,
    IdFuente        VARCHAR(10)   NOT NULL,       -- fuente de tipo 'Red Social'
    Plataforma      NVARCHAR(30)  NOT NULL,       -- Instagram | Facebook | Twitter (columna Fuente del CSV)
    Fecha           DATE          NOT NULL,
    Comentario      NVARCHAR(300) NOT NULL,
    IdClasificacion TINYINT       NOT NULL,       -- la calcula el ETL (palabras clave)
    CONSTRAINT PK_ComentariosSociales PRIMARY KEY (IdComentario),
    CONSTRAINT FK_ComSoc_Clientes        FOREIGN KEY (IdCliente)       REFERENCES dbo.Clientes (IdCliente),
    CONSTRAINT FK_ComSoc_Productos       FOREIGN KEY (IdProducto)      REFERENCES dbo.Productos (IdProducto),
    CONSTRAINT FK_ComSoc_FuenteDatos     FOREIGN KEY (IdFuente)        REFERENCES dbo.FuenteDatos (IdFuente),
    CONSTRAINT FK_ComSoc_Clasificaciones FOREIGN KEY (IdClasificacion) REFERENCES dbo.Clasificaciones (IdClasificacion),
    CONSTRAINT CK_ComSoc_Plataforma CHECK (Plataforma IN (N'Instagram', N'Facebook', N'Twitter')),
    CONSTRAINT CK_ComSoc_Comentario CHECK (LEN(LTRIM(RTRIM(Comentario))) > 0),
    CONSTRAINT UQ_ComSoc_Duplicado  UNIQUE (IdCliente, IdProducto, Plataforma, Fecha, Comentario)
);
GO

/* web_reviews.csv -> reseñas web con Rating 1 a 5 */
CREATE TABLE dbo.ResenasWeb (
    IdResena        VARCHAR(10)   NOT NULL,       -- W0001, W0002, ...
    IdCliente       INT           NOT NULL,
    IdProducto      INT           NOT NULL,
    IdFuente        VARCHAR(10)   NOT NULL,       -- fuente de tipo 'Web'
    Fecha           DATE          NOT NULL,
    Comentario      NVARCHAR(300) NOT NULL,
    Rating          TINYINT       NOT NULL,       -- 1 a 5
    IdClasificacion TINYINT       NOT NULL,       -- la calcula el ETL
    CONSTRAINT PK_ResenasWeb PRIMARY KEY (IdResena),
    CONSTRAINT FK_ResWeb_Clientes        FOREIGN KEY (IdCliente)       REFERENCES dbo.Clientes (IdCliente),
    CONSTRAINT FK_ResWeb_Productos       FOREIGN KEY (IdProducto)      REFERENCES dbo.Productos (IdProducto),
    CONSTRAINT FK_ResWeb_FuenteDatos     FOREIGN KEY (IdFuente)        REFERENCES dbo.FuenteDatos (IdFuente),
    CONSTRAINT FK_ResWeb_Clasificaciones FOREIGN KEY (IdClasificacion) REFERENCES dbo.Clasificaciones (IdClasificacion),
    CONSTRAINT CK_ResWeb_Rating     CHECK (Rating BETWEEN 1 AND 5),
    CONSTRAINT CK_ResWeb_Comentario CHECK (LEN(LTRIM(RTRIM(Comentario))) > 0),
    CONSTRAINT UQ_ResWeb_Duplicado  UNIQUE (IdCliente, IdProducto, Fecha, Comentario)
);
GO

/* =====================  AUDITORÍA DEL ETL  ===================== */

/* Registros que el proceso de carga rechaza (para el resumen de la práctica 2) */
CREATE TABLE dbo.RegistrosRechazados (
    IdRechazo     BIGINT IDENTITY(1,1) NOT NULL,
    ArchivoOrigen NVARCHAR(100) NOT NULL,         -- ej. surveys_part1.csv
    NumeroFila    INT           NULL,
    Motivo        NVARCHAR(300) NOT NULL,
    DatoOriginal  NVARCHAR(MAX) NULL,
    FechaRechazo  DATETIME2(0)  NOT NULL CONSTRAINT DF_Rechazados_Fecha DEFAULT SYSDATETIME(),
    CONSTRAINT PK_RegistrosRechazados PRIMARY KEY (IdRechazo)
);
GO

/* =====================  ÍNDICES SOBRE LLAVES FORÁNEAS  ===================== */
CREATE INDEX IX_Opiniones_Producto_Fecha ON dbo.Opiniones (IdProducto, Fecha);
CREATE INDEX IX_Opiniones_Cliente        ON dbo.Opiniones (IdCliente);
CREATE INDEX IX_Opiniones_Fuente         ON dbo.Opiniones (IdFuente);
CREATE INDEX IX_ComSoc_Producto_Fecha    ON dbo.ComentariosSociales (IdProducto, Fecha);
CREATE INDEX IX_ComSoc_Cliente           ON dbo.ComentariosSociales (IdCliente);
CREATE INDEX IX_ComSoc_Fuente            ON dbo.ComentariosSociales (IdFuente);
CREATE INDEX IX_ResWeb_Producto_Fecha    ON dbo.ResenasWeb (IdProducto, Fecha);
CREATE INDEX IX_ResWeb_Cliente           ON dbo.ResenasWeb (IdCliente);
CREATE INDEX IX_ResWeb_Fuente            ON dbo.ResenasWeb (IdFuente);
CREATE INDEX IX_Productos_Categoria      ON dbo.Productos (IdCategoria);
GO

PRINT 'Base de datos OpinionesClientesDB creada correctamente.';
GO