using BirdWare.Domain.Entities;
using BirdWare.Domain.Models;
using BirdWare.EF.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BirdWare.EF.Queries
{
    public abstract class ObservationsByTagsQueryBase<T>(
                    BirdWareContext birdWareContext, IServiceProvider serviceProvider) :
                    BaseByTagsQuery(birdWareContext, serviceProvider) where T : class
    {
        protected abstract Task<IEnumerable<T>> GenerateResultSet(IQueryable<Observation> observations);
        
        public async Task<IEnumerable<T>> GetByTags(IEnumerable<Tag> tagList)
        {
            var observations = GetData(tagList);
            return await GenerateResultSet(observations);
        }

        private IQueryable<Observation> GetData(IEnumerable<Tag> tagList)
        {
            var observations = birdWareContext.Observation.AsNoTracking();

            foreach (var tagType in TagsGroupedByTagType(tagList))
            {
                var filterImplementation = GetFilterForTagType<IObservationTagFilter>(tagType.Key);
                var result = filterImplementation?.Filter(tagType.Value, observations);
                if (result is IQueryable<Observation> observationResult)
                {
                    observations = observationResult;
                }
            }
            return observations;
        }        
    }
}