using BirdWare.Domain.Models;

namespace BirdWare.Interfaces
{
    public interface IFugleturAnalyseHandler
    {
        Task<IEnumerable<TripAnalysisResult>> Analyser(long fugleturId, AnalyseTyper analyseType);
    }
}
