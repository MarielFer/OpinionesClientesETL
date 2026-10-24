using Microsoft.Data.SqlClient;
using OpinionesClientesETL.Data.Interfaces;
using OpinionesClientesETL.Data.Models.Csv;
using OpinionesClientesETL.Data.Result;
using OpinionesClientesETL.Data.Validation;

namespace OpinionesClientesETL.Data.Services
{
    /// <summary>Carga clients.csv en la tabla Clientes.</summary>
    public class ClientService : LoadServiceBase, IClientService
    {
        public Task<LoadResult> LoadClients() =>
            CargarCsvAsync<ClientCsv>("clients.csv", async (conn, r) =>
            {
                if (!Validador.TryEnteroPositivo(r.IdCliente, out var id))
                    return (-2, $"IdCliente inválido o vacío: '{r.IdCliente}'");
                if (Validador.Vacio(r.Nombre))
                    return (-2, "Nombre obligatorio vacío");
                if (r.Nombre.Length > 100)
                    return (-2, "Nombre excede 100 caracteres");
                if (Validador.Vacio(r.Email))
                    return (-2, "Email obligatorio vacío");
                if (!Validador.EmailValido(r.Email))
                    return (-2, $"Formato de email inválido: '{r.Email}'");
                if (r.Email.Length > 150)
                    return (-2, "Email excede 150 caracteres");

                return await EjecutarInsertAsync(conn, "dbo.usp_InsertarCliente",
                    new SqlParameter("@IdCliente", id),
                    new SqlParameter("@Nombre", r.Nombre),
                    new SqlParameter("@Email", r.Email));
            });
    }
}
