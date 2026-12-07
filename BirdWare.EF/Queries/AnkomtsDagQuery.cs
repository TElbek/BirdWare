using BirdWare.Domain.Models;
using BirdWare.Domain.Utilities;
using BirdWare.EF.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace BirdWare.EF.Queries
{
    internal class AnkomtsDagQuery(BirdWareContext birdWareContext) : ContextBase(birdWareContext), IAnkomtsDagQuery
    {
        public async Task<ILookup<long, AnkomstDagBasis>> GetAnkomstData(long familieId)
        {
            var rows = await birdWareContext.Observation
                 .TagWith(StringOperations.ClassAndMethodName(
                     GetType(),
                     MethodBase.GetCurrentMethod()!))
                 .AsNoTracking()
                 .Where(o =>
                     o.Art.Gruppe.Familie.Id == familieId &&
                     o.Fugletur.Dato != null &&
                     o.Fugletur.Dato.Value.Year >= DateTime.Now.Year - 10 &&
                     o.Art.SetIDK &&
                     !o.Art.SU &&
                     o.Fugletur.Lokalitet.RegionId > 0)
                 .GroupBy(o => new
                 {
                     o.Art.Id,
                     o.Art.Navn,
                     Aarstal = o.Fugletur.Dato!.Value.Year
                 })
                 .Select(g => new
                 {
                     g.Key.Id,
                     g.Key.Navn,
                     g.Key.Aarstal,
                     MinDato = g.Min(x => x.Fugletur.Dato)
                 })
                 .ToListAsync();

            return rows
                .Select(r => new AnkomstDagBasis
                {
                    ArtId = r.Id,
                    ArtNavn = r.Navn ?? string.Empty,
                    Aarstal = r.Aarstal,
                    AnkomstDag = r.MinDato?.DayOfYear ?? 0
                })
                .ToLookup(x => x.ArtId);
        }
    }
}