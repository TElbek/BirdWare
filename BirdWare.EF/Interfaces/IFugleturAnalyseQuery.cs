using BirdWare.Domain.Models;

namespace BirdWare.EF.Interfaces
{
    public interface IFugleturAnalyseQuery
    {
        IQueryable<long> HentArtListe(long fugleturId);
        VTur FindFugletur(long fugleturId);

        Task<IEnumerable<TripAnalysisResult>>  FoersteObsIDatabasen(VTur vTur,IQueryable<long> arterForTuren);
        Task<IEnumerable<TripAnalysisResult>> FoersteObsIDK(VTur vTur,IQueryable<long> arterForTuren);
        Task<IEnumerable<TripAnalysisResult>> FoersteObsIRegion(VTur vTur,IQueryable<long> arterForTuren);
        Task<IEnumerable<TripAnalysisResult>> FoersteObsForKommune(VTur vTur,IQueryable<long> arterForTuren);
        Task<IEnumerable<TripAnalysisResult>> FoersteObsForLokalitet(VTur vTur,IQueryable<long> arterForTuren);
        Task<IEnumerable<TripAnalysisResult>> FoersteObsIAar(VTur vTur,IQueryable<long> arterForTuren);
        Task<IEnumerable<TripAnalysisResult>> FoersteObsIMaaned(VTur vTur,IQueryable<long> arterForTuren);
    }
}
