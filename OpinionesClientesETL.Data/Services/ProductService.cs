using Microsoft.Data.SqlClient;
using OpinionesClientesETL.Data.Interfaces;
using OpinionesClientesETL.Data.Models.Csv;
using OpinionesClientesETL.Data.Result;
using OpinionesClientesETL.Data.Validation;

namespace OpinionesClientesETL.Data.Services
{
    /// <summary>Carga products.csv en Productos (y crea las Categorias que falten).</summary>
    public class ProductService : LoadServiceBase, IProductService
    {
        public Task<LoadResult> LoadProducts() =>
            CargarCsvAsync<ProductCsv>("products.csv", async (conn, r) =>
            {
                if (!Validador.TryEnteroPositivo(r.IdProducto, out var id))
                    return (-2, $"IdProducto inválido o vacío: '{r.IdProducto}'");
                if (Validador.Vacio(r.Nombre))
                    return (-2, "Nombre del producto obligatorio vacío");
                if (r.Nombre.Length > 100)
                    return (-2, "Nombre del producto excede 100 caracteres");
                if (Validador.Vacio(r.Categoria))
                    return (-2, "Categoría obligatoria vacía");
                if (r.Categoria.Length > 50)
                    return (-2, "Categoría excede 50 caracteres");

                return await EjecutarInsertAsync(conn, "dbo.usp_InsertarProducto",
                    new SqlParameter("@IdProducto", id),
                    new SqlParameter("@Nombre", r.Nombre),
                    new SqlParameter("@NombreCategoria", r.Categoria));
            });
    }
}
