using OpinionesClientesETL.Data.Result;

namespace OpinionesClientesETL.Data.Interfaces
{
    public interface IFuenteService
    {
        Task<LoadResult> LoadFuentes();
    }
}
