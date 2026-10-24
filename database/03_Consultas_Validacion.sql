USE OpinionesClientesDB;
GO

-------------- "CONSULTAS DE VALIDACION" --------------------

-- 1. Conteo de registros por tabla
SELECT * FROM dbo.vw_ResumenCarga;

-- 2. Opiniones huérfanas (cliente o producto inexistente). Esperado: 0
SELECT COUNT(*) AS OpinionesHuerfanas
FROM dbo.Opiniones o
LEFT JOIN dbo.Clientes c ON c.IdCliente = o.IdCliente
LEFT JOIN dbo.Productos p ON p.IdProducto = o.IdProducto
WHERE c.IdCliente IS NULL OR p.IdProducto IS NULL;

-- 3. Comentarios sociales sin cliente (IdCliente NULL). Esperado: 88
SELECT COUNT(*) AS ComentariosSinCliente
FROM dbo.ComentariosSociales
WHERE IdCliente IS NULL;

-- 4. Rechazos agrupados por archivo y tipo de motivo
SELECT ArchivoOrigen,
       CASE WHEN Motivo LIKE 'Duplicado%' THEN 'Duplicado'
            WHEN Motivo LIKE '%el cliente%no existe%' THEN 'Integridad referencial: cliente no existe'
            WHEN Motivo LIKE '%el producto%no existe%' THEN 'Integridad referencial: producto no existe'
            ELSE Motivo END AS TipoMotivo,
       COUNT(*) AS Cantidad
FROM dbo.RegistrosRechazados
GROUP BY ArchivoOrigen,
         CASE WHEN Motivo LIKE 'Duplicado%' THEN 'Duplicado'
              WHEN Motivo LIKE '%el cliente%no existe%' THEN 'Integridad referencial: cliente no existe'
              WHEN Motivo LIKE '%el producto%no existe%' THEN 'Integridad referencial: producto no existe'
              ELSE Motivo END
ORDER BY ArchivoOrigen;

-- 5. Distribución de comentarios sociales por clasificación
SELECT cl.Nombre AS Clasificacion, COUNT(*) AS Cantidad
FROM dbo.ComentariosSociales cs
JOIN dbo.Clasificaciones cl ON cl.IdClasificacion = cs.IdClasificacion
GROUP BY cl.Nombre
ORDER BY cl.Nombre;

-- 6. Opiniones consolidadas por origen y clasificación (usa vw_TodasLasOpiniones)
SELECT Origen, Clasificacion, COUNT(*) AS Cantidad
FROM dbo.vw_TodasLasOpiniones
GROUP BY Origen, Clasificacion
ORDER BY Origen, Clasificacion;

SELECT NumeroFila, ArchivoOrigen, Motivo, DatoOriginal
FROM dbo.RegistrosRechazados
WHERE ArchivoOrigen = 'clients.csv'
  AND Motivo NOT LIKE 'Duplicado%'
ORDER BY NumeroFila;