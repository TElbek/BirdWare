using BirdWare.Domain.Entities;
using BirdWare.Domain.Models;
using BirdWare.EF.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BirdWare.EF.Queries
{
    public class FugleturAnalyseQuery(IDbContextFactory<BirdWareContext> dbContextFactory) : IFugleturAnalyseQuery
    {
        private static IQueryable<long> HentArtListe(long fugleturId, BirdWareContext birdWareContext)
        {
            return birdWareContext.Observation
                .AsNoTracking()
                .Where(o => o.FugleturId == fugleturId)
                .Select(o => o.ArtId);
        }

        public VTur FindFugletur(long fugleturId)
        {
            using var context = dbContextFactory.CreateDbContext();
            if (!context.Fugletur.Any(q => q.Id == fugleturId)) return new VTur(); 
            
            return context.Fugletur.AsNoTracking()
                    .Where(f => f.Id == fugleturId)
                    .Select(f => new VTur
                    {
                        Aarstal = f.Aarstal,
                        Maaned = f.Maaned,
                        Dato = f.Dato,
                        Id = f.Id,
                        LokalitetId = f.LokalitetId,
                        KommuneId = f.Lokalitet.KommuneId,
                        RegionId = f.Lokalitet.RegionId,
                    }).First();
        }

        public async Task<IEnumerable<TripAnalysisResult>> FoersteObsIDatabasen(VTur vTur)
        {
            using var context = await dbContextFactory.CreateDbContextAsync();
            return await context.Art.AsNoTracking()
                .Where(a =>
                    HentArtListe(vTur.Id, context).Contains(a.Id)
                    && !context.Observation.AsNoTracking().Any(o =>
                        o.ArtId == a.Id
                        && o.FugleturId < vTur.Id))
                .Select(a => TripAnalysisResultFactory(a, AnalyseTyper.FoersteObsIDatabasen))
                .ToListAsync();
        }

        public async Task<IEnumerable<TripAnalysisResult>> FoersteObsIDK(VTur vTur)
        {
            using var context = await dbContextFactory.CreateDbContextAsync();
            return await context.Art.AsNoTracking()
                .Where(a =>
                    HentArtListe(vTur.Id, context).Contains(a.Id)
                    && !context.Observation.AsNoTracking().Any(o =>
                        o.ArtId == a.Id
                        && o.FugleturId < vTur.Id
                        && o.Fugletur.Lokalitet.RegionId > 0))
                .Select(a => TripAnalysisResultFactory(a, AnalyseTyper.FoersteObsIDK))
                .ToListAsync();
        }

        public async Task<IEnumerable<TripAnalysisResult>> FoersteObsIRegion(VTur vTur)
        {
            using var context = await dbContextFactory.CreateDbContextAsync();
            return await context.Art.AsNoTracking()
                .Where(a =>
                    HentArtListe(vTur.Id, context).Contains(a.Id)
                    && !context.Observation.AsNoTracking().Any(o =>
                        o.ArtId == a.Id
                        && o.FugleturId < vTur.Id
                        && o.Fugletur.Lokalitet.RegionId == vTur.RegionId))
                .Select(a => TripAnalysisResultFactory(a, AnalyseTyper.FoersteObsIRegion))
                .ToListAsync();
        }

        public async Task<IEnumerable<TripAnalysisResult>> FoersteObsForKommune(VTur vTur)
        {
            using var context = await dbContextFactory.CreateDbContextAsync();
            return await context.Art.AsNoTracking()
                .Where(a =>
                    HentArtListe(vTur.Id, context).Contains(a.Id)
                    && !context.Observation.AsNoTracking().Any(o =>
                        o.ArtId == a.Id
                        && o.FugleturId < vTur.Id
                        && o.Fugletur.Lokalitet.RegionId == vTur.RegionId
                        && o.Fugletur.Lokalitet.KommuneId == vTur.KommuneId))
                .Select(a => TripAnalysisResultFactory(a, AnalyseTyper.FoersteObsForKommune))
                .ToListAsync();
        }

        public async Task<IEnumerable<TripAnalysisResult>> FoersteObsForLokalitet(VTur vTur)
        {
            using var context = await dbContextFactory.CreateDbContextAsync();
            return await context.Art.AsNoTracking()
                .Where(a =>
                    HentArtListe(vTur.Id, context).Contains(a.Id)
                    && !context.Observation.AsNoTracking().Any(o =>
                        o.ArtId == a.Id
                        && o.FugleturId < vTur.Id
                        && o.Fugletur.Lokalitet.RegionId == vTur.RegionId
                        && o.Fugletur.LokalitetId == vTur.LokalitetId))
                .Select(a => TripAnalysisResultFactory(a, AnalyseTyper.FoersteObsForLokalitet))
                .ToListAsync();
        }

        public async Task<IEnumerable<TripAnalysisResult>> FoersteObsIAar(VTur vTur)
        {
            using var context = await dbContextFactory.CreateDbContextAsync();
            return await context.Art.AsNoTracking()
                .Where(a =>
                    HentArtListe(vTur.Id, context).Contains(a.Id)
                    && !context.Observation.AsNoTracking().Any(o =>
                        o.ArtId == a.Id
                        && o.FugleturId < vTur.Id
                        && o.Fugletur.Dato.HasValue
                        && o.Fugletur.Dato.Value.Year == vTur.Aarstal
                        && o.Fugletur.Lokalitet.RegionId > 0))
                .Select(a => TripAnalysisResultFactory(a, AnalyseTyper.FoersteObsIAar))
                .ToListAsync();
        }

        public async Task<IEnumerable<TripAnalysisResult>> FoersteObsIMaaned(VTur vTur)
        {
            using var context = dbContextFactory.CreateDbContext();
            return await context.Art.AsNoTracking()
                .Where(a =>
                    HentArtListe(vTur.Id, context).Contains(a.Id)
                    && !context.Observation.AsNoTracking().Any(o =>
                        o.ArtId == a.Id
                        && o.FugleturId < vTur.Id
                        && o.Fugletur.Dato.HasValue
                        && o.Fugletur.Dato.Value.Month == vTur.Maaned
                        && o.Fugletur.Lokalitet.RegionId > 0))
                .Select(a => TripAnalysisResultFactory(a, AnalyseTyper.FoersteObsIMaaned))
                .ToListAsync();
        }

        private static TripAnalysisResult TripAnalysisResultFactory(Art art, AnalyseTyper analyseType)
        {
            return new()
            {
                AnalyseType = analyseType,
                ArtId = art.Id,
                ArtNavn = art.Navn ?? string.Empty,
                Speciel = art.Speciel,
                SU = art.SU
            };
        }
    }
}