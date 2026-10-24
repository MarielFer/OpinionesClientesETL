using OpinionesClientesETL.Data.Result;

namespace OpinionesClientesETL.Data.Interfaces
{
    public interface IClientService
    {
        Task<LoadResult> LoadClients();
    }
}
