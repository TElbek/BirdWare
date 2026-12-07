using BirdWare.Domain.Models;
using BirdWare.EF.Interfaces;
using BirdWare.Interfaces;

namespace BirdWare.Business
{
    public class FugleturAnalyseHandler(IFugleturAnalyseQuery analyseQuery) : IFugleturAnalyseHandler
    {
        public async Task<IEnumerable<TripAnalysisResult>> Analyser(long fugleturId, AnalyseTyper analyseType)
        {
            var vTur = analyseQuery.FindFugletur(fugleturId);
            var artsListe = analyseQuery.HentArtListe(fugleturId);

            return analyseType switch
            {
                AnalyseTyper.FoersteObsIDatabasen => 
                    [.. await analyseQuery.FoersteObsIDatabasen(vTur, artsListe)],

                AnalyseTyper.FoersteObsIDK when vTur.RegionId > 0 => 
                    [.. await analyseQuery.FoersteObsIDK(vTur, artsListe)],

                AnalyseTyper.FoersteObsIRegion => 
                    [.. await analyseQuery.FoersteObsIRegion(vTur, artsListe)],

                AnalyseTyper.FoersteObsForKommune when vTur.RegionId > 0 && vTur.KommuneId > 0 => 
                    [.. await analyseQuery.FoersteObsForKommune(vTur, artsListe)],

                AnalyseTyper.FoersteObsForLokalitet => 
                    [.. await analyseQuery.FoersteObsForLokalitet(vTur, artsListe)],

                AnalyseTyper.FoersteObsIAar when vTur.RegionId > 0 => 
                    [.. await analyseQuery.FoersteObsIAar(vTur, artsListe)],

                AnalyseTyper.FoersteObsIMaaned when vTur.RegionId > 0 => 
                    [.. await analyseQuery.FoersteObsIMaaned(vTur, artsListe)],

                _ => new List<TripAnalysisResult>()
            };
        }
    }
}