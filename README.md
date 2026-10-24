# Sistema de Análisis de Opiniones de Clientes — Proceso ETL (Práctica 2, ITLA)

Aplicación de consola en C#/.NET que lee 6 archivos CSV, los valida y los carga en la base de datos
transaccional `OpinionesClientesDB` (SQL Server), mostrando un resumen de registros procesados, insertados y rechazados.

## Requisitos
- Windows con **.NET SDK 9** (`dotnet --version` ≥ 9.0)
- **SQL Server Express** (instancia `SQLEXPRESS` o equivalente) y **SSMS**
- Los 6 CSV: `clients.csv`, `products.csv`, `fuente_datos.csv`, `surveys_part1.csv`, `social_comments.csv`, `web_reviews.csv`

## Instalación desde cero (otra computadora)
1. **Copiar el proyecto** a una carpeta (p. ej. `Documentos\OpinionesClientesETL`) y colocar los CSV en `DatosCSV\`.
2. **Crear la base de datos** (en una instancia nueva):
   en SSMS, abrir y ejecutar `database\01_Crear_BD_OpinionesClientes.sql`.
   Este script solo **crea** la base, las tablas y los índices; no borra nada. Si las tablas ya existen, SQL Server mostrará errores inofensivos del tipo "ya existe un objeto" y no modificará los datos.
3. **Crear procedimientos y vistas:** ejecutar `database\02_Procedimientos_Vistas.sql` (no destructivo, se puede repetir).
4. **Configurar** `OpinionesClientesETL.Load\App.config`:
   - `connectionStrings` → `OpinionesClientesDB`: cambiar `Server=` por el nombre de tu servidor (ej. `MI-PC\SQLEXPRESS`).
   - `appSettings` → `CsvFolder`: ruta absoluta de la carpeta con los 6 CSV.
5. **Compilar:** `dotnet build` (debe terminar en *Build succeeded*).

## Ejecutar
```powershell
cd <carpeta de la solución>
dotnet run --project OpinionesClientesETL.Load
```
Orden de carga (respeta llaves foráneas): FuenteDatos → Clientes → Productos(+Categorias) → Opiniones → ComentariosSociales → ResenasWeb.
Al final imprime una tabla con Procesados / Insertados / Rechazados / (Duplicados) por archivo y el total.

## Probar / validar (en SSMS, base `OpinionesClientesDB`)
```sql
SELECT * FROM dbo.vw_ResumenCarga;     -- filas por tabla
SELECT * FROM dbo.vw_ResumenRechazos;  -- rechazos por archivo y motivo
SELECT * FROM dbo.vw_TodasLasOpiniones;
```
Resultado esperado en una carga limpia (calculado desde los CSV; confirmar con la ejecución real):
Categorias 5, FuenteDatos 100, Clientes 500, Productos 200, Opiniones 6, ComentariosSociales 200, ResenasWeb 200, RegistrosRechazados 494.
Las 494 encuestas rechazadas tienen un cliente o producto inexistente (IDs fuera de rango en el CSV).
**Prueba de repetición:** ejecutar el programa otra vez; los conteos de las tablas de datos no deben aumentar (todo aparece como duplicado rechazado). `RegistrosRechazados` sí crece, porque cada fila rechazada por primera vez (incluidas las que antes se insertaron y ahora son duplicadas) se registra una vez.
Consultas de validación (6, solo lectura): `database\03_Consultas_Validacion.sql`.

## Estructura
- `OpinionesClientesETL.Data` — modelos CSV, interfaces, servicios de carga, validaciones (`Validador`, `Clasificador`), resultados.
- `OpinionesClientesETL.Load` — consola: `Program.cs`, `Host/AppHost.cs` (inyección de dependencias), `App.config`.
- `database` — scripts SQL. `DatosCSV` — datos de origen. `evidencias` — capturas.
Detalles técnicos y decisiones: ver `CONTEXTO_PROYECTO.md`.

## Arquitectura (basada en el ejemplo del profesor `CargaInventarioDiario`)
Proyecto de datos + proyecto ejecutable, Generic Host con inyección de dependencias, servicios con interfaz, CsvHelper para leer,
procedimientos almacenados con ADO.NET (`SqlCommand`) para insertar, resultado de operación (`Success`, `Message`) ampliado con contadores.
