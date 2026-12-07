using BirdWare.Domain.Models;

namespace BirdWare.EF.Interfaces
{
    public interface IFugleturAnalyseQuery
    {
        VTur FindFugletur(long fugleturId);

        Task<IEnumerable<TripAnalysisResult>> FoersteObsIDatabasen(VTur vTur);
        Task<IEnumerable<TripAnalysisResult>> FoersteObsIDK(VTur vTur);
        Task<IEnumerable<TripAnalysisResult>> FoersteObsIRegion(VTur vTur);
        Task<IEnumerable<TripAnalysisResult>> FoersteObsForKommune(VTur vTur);
        Task<IEnumerable<TripAnalysisResult>> FoersteObsForLokalitet(VTur vTur);
        Task<IEnumerable<TripAnalysisResult>> FoersteObsIAar(VTur vTur);
        Task<IEnumerable<TripAnalysisResult>> FoersteObsIMaaned(VTur vTur);
    }
}
