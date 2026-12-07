using BirdWare.Domain.Entities;
using BirdWare.Domain.Models;
using BirdWare.EF.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BirdWare.EF.Queries
{
    public class FugletureByTagsQuery(
                    BirdWareContext birdWareContext, IServiceProvider serviceProvider) : 
                    BaseByTagsQuery(birdWareContext, serviceProvider), IFugletureByTagsQuery
    {        
        public Task<IEnumerable<VTur>> GetFugletureByTags(IEnumerable<Tag> tagList)
        {
            var fugleture = birdWareContext.Fugletur.AsNoTracking();

            foreach (var tagType in TagsGroupedByTagType(tagList))
            {
                var fugleturTagFilter = GetFilterForTagType<IFugleturTagFilter>(tagType.Key);
                var result = fugleturTagFilter?.Filter(tagType.Value, fugleture);
                if (result is IQueryable<Fugletur> fugleturResult)
                {
                    fugleture = fugleturResult;
                }
            };

            return GenerateResultSet(fugleture);
        }

        private static async Task<IEnumerable<VTur>> GenerateResultSet(IQueryable<Fugletur> fugleture)
        {
            var listeAfFugleture = await fugleture
                    .Include(i => i.Lokalitet)
                    .Include(i => i.Lokalitet.Region)
                    .Include(i => i.Observationer)
                    .OrderByDescending(r => r.Id)
                    .Take(30)
                    .ToListAsync();

            return listeAfFugleture.Select(VTur.MapFromFugletur);
        }
    }
}