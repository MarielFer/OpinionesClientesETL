using OpinionesClientesETL.Data.Result;

namespace OpinionesClientesETL.Data.Interfaces
{
    public interface ISurveyService
    {
        Task<LoadResult> LoadSurveys();
    }
}
