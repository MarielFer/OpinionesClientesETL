using OpinionesClientesETL.Data.Result;

namespace OpinionesClientesETL.Data.Interfaces
{
    public interface IWebReviewService
    {
        Task<LoadResult> LoadWebReviews();
    }
}
