using BirdWare.Domain.Models;
using BirdWare.EF.Interfaces;
using BirdWare.Interfaces;

namespace BirdWare.Business
{
    public class FugleturAnalyseHandler(IFugleturAnalyseQuery analyseQuery) : IFugleturAnalyseHandler
    {
        public async Task<IEnumerable<TripAnalysisResult>> Analyser(long fugleturId)
        {
            var vTur = analyseQuery.FindFugletur(fugleturId);

            var taskList = new List<Task<IEnumerable<TripAnalysisResult>>>
            {
                analyseQuery.FoersteObsIDatabasen(vTur),
                analyseQuery.FoersteObsForLokalitet(vTur),
                analyseQuery.FoersteObsIRegion(vTur)
            };

            if (vTur.RegionId > 0)
            {
                taskList.Add(analyseQuery.FoersteObsIDK(vTur));
                taskList.Add(analyseQuery.FoersteObsIAar(vTur));
                taskList.Add(analyseQuery.FoersteObsIMaaned(vTur));
                if (vTur.KommuneId > 0)
                {
                    taskList.Add(analyseQuery.FoersteObsForKommune(vTur));
                }
            }

            await Task.WhenAll(taskList);
            return taskList
                    .SelectMany(t => t.Result)
                    .OrderBy(o => o.AnalyseType)
                    .ThenBy(o => o.ArtNavn);
        }
    }
}