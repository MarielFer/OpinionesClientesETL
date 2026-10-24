using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using OpinionesClientesETL.Data.Interfaces;
using OpinionesClientesETL.Data.Result;
using OpinionesClientesETL.Load;

Console.OutputEncoding = System.Text.Encoding.UTF8;
using var host = AppHost.CreateHost(args);

var resultados = new List<LoadResult>();

// Se piden los servicios al host (inyección de dependencias).
var fuentes = host.Services.GetRequiredService<IFuenteService>();
var clientes = host.Services.GetRequiredService<IClientService>();
var productos = host.Services.GetRequiredService<IProductService>();
var encuestas = host.Services.GetRequiredService<ISurveyService>();
var sociales = host.Services.GetRequiredService<ISocialCommentService>();
var resenas = host.Services.GetRequiredService<IWebReviewService>();

// Orden de carga según las llaves foráneas:
// primero catálogos y tablas maestras, después las tablas que dependen de ellas.
var pasos = new List<Func<Task<LoadResult>>>
{
    fuentes.LoadFuentes,
    clientes.LoadClients,
    productos.LoadProducts,
    encuestas.LoadSurveys,
    sociales.LoadSocialComments,
    resenas.LoadWebReviews
};

var reloj = Stopwatch.StartNew();
Console.WriteLine("Iniciando carga de OpinionesClientesDB...\n");

foreach (var paso in pasos)
{
    var r = await paso();
    resultados.Add(r);
    Console.WriteLine($"{r.Archivo}: {(r.Success ? "terminado" : "FALLÓ")}");

    if (!r.Success)
    {
        // Si un archivo falla, los que dependen de él no se pueden cargar bien.
        Console.WriteLine($"  {r.Message}");
        Console.WriteLine("Se detiene la carga para no dejar datos inconsistentes.");
        break;
    }
}
reloj.Stop();

// ---------- Resumen final ----------
Console.WriteLine();
Console.WriteLine("================ RESUMEN DE CARGA ================");
Console.WriteLine($"{"Archivo",-22}{"Procesados",11}{"Insertados",11}{"Rechazados",11}{"(Duplic.)",10}");
Console.WriteLine(new string('-', 65));
foreach (var r in resultados)
    Console.WriteLine($"{r.Archivo,-22}{r.Procesados,11}{r.Insertados,11}{r.Rechazados,11}{r.Duplicados,10}");
Console.WriteLine(new string('-', 65));
Console.WriteLine($"{"TOTAL",-22}{resultados.Sum(x => x.Procesados),11}{resultados.Sum(x => x.Insertados),11}{resultados.Sum(x => x.Rechazados),11}{resultados.Sum(x => x.Duplicados),10}");
Console.WriteLine("==================================================");
Console.WriteLine($"Duración: {reloj.Elapsed.TotalSeconds:F1} segundos");
Console.WriteLine("Las filas rechazadas y sus motivos están en la tabla RegistrosRechazados (vista vw_ResumenRechazos).");
Console.WriteLine(resultados.Count == pasos.Count && resultados.All(x => x.Success)
    ? "Proceso finalizado."
    : "Proceso finalizado CON ERRORES.");
