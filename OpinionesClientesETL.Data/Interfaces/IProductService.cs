using OpinionesClientesETL.Data.Result;

namespace OpinionesClientesETL.Data.Interfaces
{
    public interface IProductService
    {
        Task<LoadResult> LoadProducts();
    }
}
