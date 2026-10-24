using OpinionesClientesETL.Data.Result;

namespace OpinionesClientesETL.Data.Interfaces
{
    public interface ISocialCommentService
    {
        Task<LoadResult> LoadSocialComments();
    }
}
